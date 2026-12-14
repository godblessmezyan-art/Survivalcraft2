using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using Engine;

namespace SCIEPort.Features.CelestialCodex.Mod
{
    // Uses only JNI entry points verified in the retained x25 Mono.Android assembly.
    // Framework Fragment/SAF code is an original, embedded DEX, without a second managed assembly.
    internal sealed class AndroidBookPicker
    {
        internal const string Resource = "SCIEPort.CelestialCodex.DocumentPicker.dex";
        private static Jni jni;
        private static IntPtr bridge;
        private static string cacheRoot;
        private static AndroidBookPicker active;
        private static readonly HashSet<string> owned = new HashSet<string>(StringComparer.Ordinal);
        private readonly Action<string> completed;
        private AndroidBookPicker(Action<string> completed,bool audio) { this.completed=completed;this.audio=audio; }
        internal static bool Available => typeof(Window).GetProperty("Activity",BindingFlags.Public|BindingFlags.Static)!=null;
        private readonly bool audio;
        private static IntPtr EnsureBridge()
        {
            object activity=typeof(Window).GetProperty("Activity").GetValue(null,null);
            if(activity==null) throw new InvalidOperationException("Android Activity is unavailable");
            IntPtr handle=(IntPtr)activity.GetType().GetProperty("Handle").GetValue(activity,null);
            if(handle==IntPtr.Zero) throw new InvalidOperationException("Android Activity handle is unavailable");
            if(jni==null) jni=new Jni();
            if(bridge==IntPtr.Zero) Load(handle);
            return handle;
        }
        internal static string PianoTitle()
        {
            IntPtr activity=EnsureBridge();
            jni.StaticVoid(bridge,"initPiano","(Landroid/app/Activity;)V",activity);
            return jni.StaticText(bridge,"pianoTitle");
        }
        internal static int PianoState() => jni.StaticInt(bridge,"pianoState");
        internal static int PianoPosition() => jni.StaticInt(bridge,"pianoPosition");
        internal static int PianoDuration() => jni.StaticInt(bridge,"pianoDuration");
        internal static void PausePiano() => jni.StaticVoid(bridge,"pausePiano","()V");
        internal static void StopPiano() => jni.StaticVoid(bridge,"stopPiano","()V");
        internal static void StartBroadcast(int position)
        {
            IntPtr ms=jni.Text(position.ToString(System.Globalization.CultureInfo.InvariantCulture));
            try { jni.StaticVoid(bridge,"startBroadcast","(Ljava/lang/String;)V",ms); }
            finally { jni.DeleteLocal(ms); }
        }
        internal static void StopBroadcast() => jni.StaticVoid(bridge,"stopBroadcast","()V");
        internal static string BroadcastFrame() => jni.StaticText(bridge,"broadcastFrame");
        internal static void PlayPiano(float volume)
        {
            IntPtr level=jni.Text(volume.ToString(System.Globalization.CultureInfo.InvariantCulture));
            try { jni.StaticVoid(bridge,"playPiano","(Ljava/lang/String;)V",level); }
            finally { jni.DeleteLocal(level); }
        }
        internal static bool TryChoose(Action<string> completed) => Launch(completed,false);
        internal static bool TryChooseMusic(Action<string> completed) => Launch(completed,true);
        private static bool Launch(Action<string> completed,bool audio)
        {
            if(!Available) return false;
            if(active!=null){BookFilePicker.LastError="文件选择器已打开";return false;}
            AndroidBookPicker operation=null;
            try
            {
                PickerDiagnostic.Write("activity");
                IntPtr handle=EnsureBridge();
                operation=new AndroidBookPicker(completed,audio);active=operation;
                Window.Frame+=operation.Poll;
                PickerDiagnostic.Write("start");
                jni.StaticVoid(bridge,audio?"startAudio":"start","(Landroid/app/Activity;)V",handle);
                PickerDiagnostic.Write("waiting");
                return true;
            }
            catch(Exception error)
            {
                if(operation!=null)
                {
                    operation.Stop();
                    try{jni.StaticVoid(bridge,"cancel","()V");}catch(Exception){}
                }
                BookFilePicker.LastError=audio?"无法打开文件选择器":"系统选书启动失败";
                PickerDiagnostic.Write("launch-failed",error);
                Log.Warning("[CelestialCodex] Android picker: "+error);
                return false;
            }
        }
        private static void Load(IntPtr activity)
        {
            PickerDiagnostic.Write("cache-paths");
            string directory=jni.Path(activity,"getCodeCacheDir");
            cacheRoot=jni.Path(activity,"getCacheDir")+"/CelestialCodexPicker/";
            byte[] dex;
            using(Stream input=typeof(AndroidBookPicker).Assembly.GetManifestResourceStream(Resource))
            {
                if(input==null) throw new InvalidDataException("Document picker resource missing");
                dex=Core.BoundedCache.ReadLimited(input,128*1024);
            }
            string hash;
            using(SHA256 sha=SHA256.Create()) hash=BitConverter.ToString(sha.ComputeHash(dex)).Replace("-","");
            string path=Path.Combine(directory,"scie-codex-"+hash+".dex");
            if(!File.Exists(path))
            {
                // Android 14 requires dynamically loaded code to be read-only before it is written.
                try
                {
                    using(var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read))
                    {
                        PickerDiagnostic.Write("protect-new-dex");
                        jni.ReadOnly(path);
                        output.Write(dex,0,dex.Length);
                    }
                }
                catch { try{File.Delete(path);}catch(Exception){} throw; }
            }
            else
            {
                using(var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
                using(SHA256 sha=SHA256.Create())
                    if(BitConverter.ToString(sha.ComputeHash(Core.BoundedCache.ReadLimited(input,128*1024))).Replace("-","")!=hash) throw new InvalidDataException("Picker code cache mismatch");
                PickerDiagnostic.Write("protect-cached-dex");
                jni.ReadOnly(path);
            }
            IntPtr loader=IntPtr.Zero,parent=IntPtr.Zero,dexPath=IntPtr.Zero,optPath=IntPtr.Zero,kind=IntPtr.Zero,name=IntPtr.Zero,local=IntPtr.Zero,candidate=IntPtr.Zero;
            try
            {
                PickerDiagnostic.Write("dex-loader");
                parent=jni.Object(activity,"getClassLoader","()Ljava/lang/ClassLoader;");
                kind=jni.Find("dalvik/system/DexClassLoader");dexPath=jni.Text(path);optPath=jni.Text(directory);
                loader=jni.New(kind,"(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/ClassLoader;)V",dexPath,optPath,IntPtr.Zero,parent);
                name=jni.Text("org.scieport.codex.CodexDocumentPicker");
                PickerDiagnostic.Write("load-picker-class");
                local=jni.Object(loader,"loadClass","(Ljava/lang/String;)Ljava/lang/Class;",name);
                candidate=jni.Global(local);
                // Validate all callback surfaces before opening the system UI.
                PickerDiagnostic.Write("validate-picker-methods");
                jni.StaticMethod(candidate,"start","(Landroid/app/Activity;)V");
                jni.StaticMethod(candidate,"getState","()I");jni.StaticMethod(candidate,"getPath","()Ljava/lang/String;");
                jni.StaticMethod(candidate,"getError","()Ljava/lang/String;");jni.StaticMethod(candidate,"cancel","()V");
                bridge=candidate;candidate=IntPtr.Zero;
            }
            finally
            {
                jni.DeleteLocal(loader);jni.DeleteLocal(parent);jni.DeleteLocal(dexPath);jni.DeleteLocal(optPath);
                jni.DeleteGlobal(kind);jni.DeleteLocal(name);jni.DeleteLocal(local);jni.DeleteGlobal(candidate);
            }
        }
        private void Poll()
        {
            string selected=null;
            Exception failure=null;
            try
            {
                int state=jni.StaticInt(bridge,"getState");
                if(state==1) return;
                if(state==2 && audio)
                {
                    selected=jni.StaticText(bridge,"pianoTitle");
                    if(string.IsNullOrEmpty(selected)) throw new InvalidDataException("Missing music title");
                }
                else if(state==2)
                {
                    selected=jni.StaticText(bridge,"getPath");
                    string full=Path.GetFullPath(selected);
                    if(!full.StartsWith(cacheRoot,StringComparison.Ordinal)||!File.Exists(full)) throw new InvalidDataException("Unexpected selected file");
                    Core.BookImportService.FileName(full);
                    lock(owned) owned.Add(full);
                    selected=full;
                }
                else if(state==4) BookFilePicker.LastError=jni.StaticText(bridge,"getError")??"选书失败";
            }
            catch(Exception error)
            {
                failure=error;
                selected=null;
                BookFilePicker.LastError=audio?"导入失败":"选书失败，请重试";Log.Warning("[CelestialCodex] Picker result: "+error);
                try{jni.StaticVoid(bridge,"cancel","()V");}catch(Exception){}
            }
            PickerDiagnostic.Write(selected!=null?"selected":"finished-without-file",failure);
            Stop();completed(selected);
        }
        private void Stop(){Window.Frame-=Poll;if(active==this) active=null;}
        internal static void Cancel(Action<string> callback)
        {
            AndroidBookPicker operation=active;
            if(operation==null||!ReferenceEquals(operation.completed,callback)) return;
            operation.Stop();
            PickerDiagnostic.Write("cancel");
            try{jni.StaticVoid(bridge,"cancel","()V");}catch(Exception error){Log.Warning("[CelestialCodex] Picker cancel: "+error.Message);}
        }
        internal static void Release(string path)
        {
            if(path==null) return;
            lock(owned) if(!owned.Remove(path)) return;
            try
            {
                File.Delete(path);
                Directory.Delete(Path.GetDirectoryName(path)); // Only the owned UUID directory; never recursive.
            }
            catch(Exception error){Log.Warning("[CelestialCodex] Picker temporary file: "+error.Message);}
        }

        internal sealed class Jni
        {
            private readonly Type api,values,ownership;
            private readonly Dictionary<string,MethodInfo> methods=new Dictionary<string,MethodInfo>();
            internal Jni() : this(Type.GetType("Android.Runtime.JNIEnv, Mono.Android",true),
                Type.GetType("Android.Runtime.JValue, Mono.Android",true),
                Type.GetType("Android.Runtime.JniHandleOwnership, Mono.Android",true)) { }
            internal Jni(Type api,Type values,Type ownership)
            {
                this.api=api;this.values=values;this.ownership=ownership;
                // Refuse a changed or stripped managed bridge before any external UI is started.
                Method("FindClass",typeof(string));Method("NewString",typeof(string));
                Method("NewGlobalRef",typeof(IntPtr));Method("DeleteGlobalRef",typeof(IntPtr));
                Method("DeleteLocalRef",typeof(IntPtr));Method("GetObjectClass",typeof(IntPtr));
                Method("GetMethodID",typeof(IntPtr),typeof(string),typeof(string));
                Method("GetStaticMethodID",typeof(IntPtr),typeof(string),typeof(string));
                Method("CallObjectMethod",typeof(IntPtr),typeof(IntPtr),values.MakeArrayType());
                Method("CallStaticVoidMethod",typeof(IntPtr),typeof(IntPtr),values.MakeArrayType());
                Method("CallStaticIntMethod",typeof(IntPtr),typeof(IntPtr),values.MakeArrayType());
                Method("CallStaticObjectMethod",typeof(IntPtr),typeof(IntPtr),values.MakeArrayType());
                Method("CallBooleanMethod",typeof(IntPtr),typeof(IntPtr),values.MakeArrayType());
                Method("NewObject",typeof(IntPtr),typeof(IntPtr),values.MakeArrayType());
                Method("GetString",typeof(IntPtr),ownership);
            }
            private MethodInfo Method(string name,params Type[] parameters)
            {
                MethodInfo method;
                if(!methods.TryGetValue(name,out method))
                {
                    method=api.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,parameters,null);
                    if(method==null) throw new MissingMethodException("JNIEnv."+name);
                    methods.Add(name,method);
                }
                return method;
            }
            private object Invoke(string name,Type[] signature,params object[] args) => Method(name,signature).Invoke(null,args);
            private Array Args(object[] arguments)
            {
                Array array=Array.CreateInstance(values,arguments.Length);
                for(int i=0;i<arguments.Length;i++) array.SetValue(Activator.CreateInstance(values,new[]{arguments[i]}),i);
                return array;
            }
            private static IntPtr Required(IntPtr value)
            {
                if(value==IntPtr.Zero) throw new InvalidOperationException("Null JNI handle");
                return value;
            }
            // Xamarin's retained FindClass(string) promotes the class to a GLOBAL ref.
            // This differs from native JNI FindClass; GetObjectClass still returns LOCAL.
            internal IntPtr Find(string name) => Required((IntPtr)Invoke("FindClass",new[]{typeof(string)},name));
            internal IntPtr Text(string text) => Required((IntPtr)Invoke("NewString",new[]{typeof(string)},text));
            internal IntPtr Global(IntPtr value) => Required((IntPtr)Invoke("NewGlobalRef",new[]{typeof(IntPtr)},Required(value)));
            internal void DeleteLocal(IntPtr value){if(value!=IntPtr.Zero) Invoke("DeleteLocalRef",new[]{typeof(IntPtr)},value);}
            internal void DeleteGlobal(IntPtr value){if(value!=IntPtr.Zero) Invoke("DeleteGlobalRef",new[]{typeof(IntPtr)},value);}
            internal IntPtr StaticMethod(IntPtr type,string name,string signature) => Required((IntPtr)Invoke("GetStaticMethodID",new[]{typeof(IntPtr),typeof(string),typeof(string)},Required(type),name,signature));
            private IntPtr Member(IntPtr type,string name,string signature) => Required((IntPtr)Invoke("GetMethodID",new[]{typeof(IntPtr),typeof(string),typeof(string)},Required(type),name,signature));
            private object Call(string name,IntPtr target,IntPtr method,IntPtr[] args)
            {
                var parameters = new object[args.Length];
                for (int i = 0; i < args.Length; i++) parameters[i] = args[i];
                return CallValues(name,target,method,parameters);
            }
            private object CallValues(string name, IntPtr target, IntPtr method, object[] args)
                => Invoke(name,new[]{typeof(IntPtr),typeof(IntPtr),values.MakeArrayType()},Required(target),Required(method),Args(args));
            internal IntPtr New(IntPtr type,string signature,params IntPtr[] args) => Required((IntPtr)Call("NewObject",type,Member(type,"<init>",signature),args));
            internal IntPtr Object(IntPtr target,string name,string signature,params IntPtr[] args)
            {
                IntPtr type=Required((IntPtr)Invoke("GetObjectClass",new[]{typeof(IntPtr)},Required(target)));
                try{return (IntPtr)Call("CallObjectMethod",target,Member(type,name,signature),args);}finally{DeleteLocal(type);}
            }
            internal void StaticVoid(IntPtr type,string name,string signature,params IntPtr[] args) => Call("CallStaticVoidMethod",type,StaticMethod(type,name,signature),args);
            internal int StaticInt(IntPtr type,string name) => (int)Call("CallStaticIntMethod",type,StaticMethod(type,name,"()I"),new IntPtr[0]);
            internal string String(IntPtr value)
            {
                try{return value==IntPtr.Zero?null:(string)Invoke("GetString",new[]{typeof(IntPtr),ownership},value,Enum.ToObject(ownership,0));}
                finally{DeleteLocal(value);}
            }
            internal string StaticText(IntPtr type,string name) => String((IntPtr)Call("CallStaticObjectMethod",type,StaticMethod(type,name,"()Ljava/lang/String;"),new IntPtr[0]));
            internal IntPtr StaticObject(IntPtr type,string name,string signature,params IntPtr[] args)
                => (IntPtr)Call("CallStaticObjectMethod",type,StaticMethod(type,name,signature),args);
            internal IntPtr ObjectWithInt(IntPtr target,string name,string signature,IntPtr text,int flags)
                => (IntPtr)CallMember("CallObjectMethod",target,name,signature,text,flags);
            internal void Void(IntPtr target,string name,string signature,IntPtr argument)
                => CallMember("CallVoidMethod",target,name,signature,argument);
            private object CallMember(string call,IntPtr target,string name,string signature,params object[] args)
            {
                IntPtr type=Required((IntPtr)Invoke("GetObjectClass",new[]{typeof(IntPtr)},Required(target)));
                try { return CallValues(call,target,Member(type,name,signature),args); }
                finally { DeleteLocal(type); }
            }
            private object Field(string getter,IntPtr target,string name,string signature)
            {
                IntPtr type=Required((IntPtr)Invoke("GetObjectClass",new[]{typeof(IntPtr)},Required(target)));
                try
                {
                    IntPtr field=(IntPtr)Invoke("GetFieldID",new[]{typeof(IntPtr),typeof(string),typeof(string)},type,name,signature);
                    return Invoke(getter,new[]{typeof(IntPtr),typeof(IntPtr)},target,Required(field));
                }
                finally { DeleteLocal(type); }
            }
            internal IntPtr ObjectField(IntPtr target,string name,string signature)
                => (IntPtr)Field("GetObjectField",target,name,signature);
            internal int IntField(IntPtr target,string name) => (int)Field("GetIntField",target,name,"I");
            internal int ArrayLength(IntPtr array) => (int)Invoke("GetArrayLength",new[]{typeof(IntPtr)},Required(array));
            internal IntPtr ArrayItem(IntPtr array,int index)
                => (IntPtr)Invoke("GetObjectArrayElement",new[]{typeof(IntPtr),typeof(int)},Required(array),index);
            internal string Path(IntPtr activity,string name)
            {
                IntPtr file=Object(activity,name,"()Ljava/io/File;");
                try{return String(Object(file,"getAbsolutePath","()Ljava/lang/String;"));}finally{DeleteLocal(file);}
            }
            internal void ReadOnly(string path)
            {
                IntPtr kind=IntPtr.Zero,text=IntPtr.Zero,file=IntPtr.Zero;
                try
                {
                    kind=Find("java/io/File");text=Text(path);
                    file=New(kind,"(Ljava/lang/String;)V",text);
                    if(!(bool)Call("CallBooleanMethod",file,Member(kind,"setReadOnly","()Z"),new IntPtr[0])) throw new IOException("Cannot protect picker code");
                }
                finally{DeleteLocal(file);DeleteLocal(text);DeleteGlobal(kind);}
            }
        }
    }
}
