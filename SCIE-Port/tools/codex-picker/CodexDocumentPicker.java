package org.scieport.codex;

import android.app.Activity;
import android.app.Application;
import android.app.Fragment;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.media.MediaPlayer;
import android.media.MediaCodec;
import android.media.MediaExtractor;
import android.media.MediaFormat;
import android.util.Base64;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.util.concurrent.ArrayBlockingQueue;
import android.media.MediaMetadataRetriever;
import android.content.SharedPreferences;
import java.io.FileInputStream;
import android.os.Bundle;
import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.IOException;
import java.io.InterruptedIOException;
import java.util.UUID;

/** Original bridge for the trimmed x25 Android host. No Activity manifest entry or AndroidX dependency. */
public final class CodexDocumentPicker extends Fragment {
    private static final int REQUEST = 17220;
    private static final int LIMIT = 8 * 1024 * 1024;
    private static volatile int state;
    private static volatile int generation;
    private static volatile String path;
    private static volatile String error;
    private static CodexDocumentPicker active;
    private static ActivityGuard guard;
    private int ticket;
    private boolean audio;
    private static final int AUDIO_LIMIT = 96 * 1024 * 1024;
    private static File song;
    private static SharedPreferences library;

    public static synchronized void initPiano(Activity activity) {
        song = new File(activity.getFilesDir(), "SCIEPortPiano.audio");
        library = activity.getSharedPreferences("SCIEPortPiano", 0);
    }

    public static String pianoTitle() {
        return song != null && song.isFile() ? library.getString("title", "本地音乐") : null;
    }

    public static void startAudio(Activity activity) {
        initPiano(activity);
        launch(activity, true);
    }

    public static int getState() { return state; }
    public static String getPath() { return path; }
    public static String getError() { return error; }

    public static void start(Activity activity) { launch(activity, false); }

    private static synchronized void launch(final Activity activity, final boolean music) {
        if (state == 1) throw new IllegalStateException("选择器已打开");
        path = null; error = null; state = 1;
        final int next = ++generation;
        activity.runOnUiThread(new Runnable() {
            public void run() {
                if (next != generation) return;
                try {
                    if (!onlyPicker(activity)) throw new IllegalStateException("Native fragment host is busy");
                    guard = new ActivityGuard(activity);
                    activity.getApplication().registerActivityLifecycleCallbacks(guard);
                    CodexDocumentPicker picker = new CodexDocumentPicker();
                    picker.ticket = next; picker.audio = music; active = picker;
                    activity.getFragmentManager().beginTransaction()
                        .add(picker, "SCIEPort.CodexPicker").commitAllowingStateLoss();
                } catch (Exception failure) { fail(next, "无法打开系统文件选择器"); }
            }
        });
    }

    public static synchronized void cancel() {
        ++generation; state = 3;
        String selected = path; path = null;
        if (selected != null) {
            File file = new File(selected); file.delete(); file.getParentFile().delete();
        }
        final CodexDocumentPicker picker = active;
        if (picker != null && picker.getActivity() != null) {
            picker.getActivity().runOnUiThread(new Runnable() {
                public void run() { picker.detach(); }
            });
        } else if (guard != null) guard.owner.runOnUiThread(guard);
    }

    @Override public void onCreate(Bundle saved) {
        super.onCreate(saved);
        setRetainInstance(true);
        if (saved != null) { fail(generation, "选择已中断，请重新选择"); detach(); return; }
        try {
            Intent intent = new Intent("android.intent.action.OPEN_DOCUMENT");
            intent.addCategory("android.intent.category.OPENABLE");
            intent.setType("*/*");
            intent.putExtra("android.intent.extra.MIME_TYPES", audio ? new String[] {
                "audio/*", "application/ogg", "application/octet-stream"
            } : new String[] {
                "text/plain", "application/epub+zip", "application/octet-stream"
            });
            intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
            startActivityForResult(intent, REQUEST);
        } catch (Exception failure) { fail(ticket, "系统未提供文件选择器"); detach(); }
    }

    @Override public void onActivityResult(int request, int result, Intent data) {
        super.onActivityResult(request, result, data);
        if (request != REQUEST || ticket != generation) return;
        if (result != Activity.RESULT_OK || data == null || data.getData() == null) {
            state = 3; detach(); return;
        }
        final Uri uri = data.getData();
        final Activity activity = getActivity();
        final int current = ticket;
        final boolean music = audio;
        new Thread(new Runnable() {
            public void run() { copy(activity, uri, current, music); }
        }, "CodexDocumentImport").start();
        detach();
    }

    private void detach() {
        try {
            if (getFragmentManager() != null)
                getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();
        } catch (Exception ignored) { }
        if (active == this) active = null;
        if (guard != null) { guard.release(); guard = null; }
    }

    private static boolean onlyPicker(Activity activity) {
        try {
            Object result;
            try {
                result = android.app.FragmentManager.class.getMethod("getFragments").invoke(activity.getFragmentManager());
            } catch (NoSuchMethodException legacy) {
                if (android.os.Build.VERSION.SDK_INT >= 26) return false;
                // Android 6/7 AOSP uses this ArrayList before the public API was introduced.
                java.lang.reflect.Field field = activity.getFragmentManager().getClass().getDeclaredField("mActive");
                field.setAccessible(true);
                result = field.get(activity.getFragmentManager());
            }
            if (result == null) return true;
            for (Object fragment : (java.util.List<?>)result)
                if (fragment != null && !(fragment instanceof CodexDocumentPicker)) return false;
            return true;
        } catch (Exception unsupported) { return false; }
    }

    // A dynamically loaded Fragment class cannot be resolved by a fresh APK process before mods load.
    // Keep the live result callback, but exclude our sole fragment from saved Activity restoration.
    private static final class ActivityGuard implements Application.ActivityLifecycleCallbacks, Runnable {
        private final Activity owner;
        ActivityGuard(Activity owner) { this.owner = owner; }
        void release() { owner.getApplication().unregisterActivityLifecycleCallbacks(this); }
        public void run() {
            release();
            if (guard != this) return;
            if (active != null) active.detach();
            else guard = null;
        }
        public void onActivitySaveInstanceState(Activity activity, Bundle saved) {
            if (activity == owner && active != null && onlyPicker(activity)) saved.remove("android:fragments");
        }
        public void onActivityCreated(Activity a, Bundle b) { }
        public void onActivityStarted(Activity a) { }
        public void onActivityResumed(Activity a) { }
        public void onActivityPaused(Activity a) { }
        public void onActivityStopped(Activity a) { }
        public void onActivityDestroyed(Activity a) { if (a == owner) release(); }
    }

    private static synchronized void fail(int current, String message) {
        if (current != generation) return;
        error = message; state = 4;
        if (guard != null) guard.owner.runOnUiThread(guard);
    }

    private static void copy(Activity activity, Uri uri, int current, boolean music) {
        File folder = null, file = null;
        boolean published = false;
        try {
            String name = null;
            Cursor cursor = activity.getContentResolver().query(uri, new String[] {"_display_name"}, null, null, null);
            if (cursor != null) try {
                if (cursor.moveToFirst()) name = cursor.getString(0);
            } finally { cursor.close(); }
            if (name != null) name = name.trim();
            validateName(name, music);
            File root = new File(activity.getCacheDir(), "CelestialCodexPicker");
            folder = new File(root, UUID.randomUUID().toString());
            if (!folder.mkdirs()) throw new IllegalStateException("缓存无法创建");
            file = new File(folder, name);
            InputStream input = activity.getContentResolver().openInputStream(uri);
            if (input == null) throw new IllegalStateException("文件无法读取");
            try {
                FileOutputStream output = new FileOutputStream(file);
                try {
                    copyLimited(input, output, current, music);
                } finally { output.close(); }
            } finally { input.close(); }
            int duration = 0;
            if (music) {
                // Validate a local descriptor on the copy worker before replacing the last song.
                MediaPlayer probe = new MediaPlayer();
                try {
                    source(probe, file);
                    probe.prepare();
                    duration = probe.getDuration();
                    if (duration <= 0) throw new IllegalArgumentException("音频无效");
                } finally { probe.release(); }
                name = musicTitle(file, name);
            }
            synchronized (CodexDocumentPicker.class) {
                if (current != generation) return;
                if (music) {
                    if (!file.renameTo(song)) throw new IOException("无法保存音乐");
                    library.edit().putString("title", name).putInt("duration", duration).apply();
                    // Never expose the persistent song to book staging cleanup or cancel().
                } else {
                    path = file.getAbsolutePath();
                    published = true;
                }
                state = 2;
            }
        } catch (IllegalArgumentException failure) { fail(current, failure.getMessage()); }
          catch (Exception failure) { fail(current, "文件读取失败，请重新选择"); }
        finally {
            if (!published) {
                if (file != null) file.delete();
                if (folder != null) folder.delete();
            }
        }
    }

    static int copyLimited(InputStream input, OutputStream output, int current) throws IOException {
        return copyLimited(input, output, current, false);
    }

    static int copyLimited(InputStream input, OutputStream output, int current, boolean music) throws IOException {
        int limit = music ? AUDIO_LIMIT : LIMIT;
        byte[] buffer = new byte[8192]; int count, total = 0;
        while ((count = input.read(buffer)) != -1) {
            if (current != generation) throw new InterruptedIOException("选择已取消");
            if (count > limit - total) throw new IllegalArgumentException(music ? "音乐超过96 MiB" : "图书超过8 MiB");
            output.write(buffer, 0, count); total += count;
        }
        if (current != generation) throw new InterruptedIOException("选择已取消");
        if (total == 0) throw new IllegalArgumentException("文件内容为空");
        return total;
    }

    static void validateName(String name) { validateName(name, false); }

    static void validateName(String name, boolean music) {
        if (name == null || name.length() == 0 || name.length() > 150 || name.startsWith("."))
            throw new IllegalArgumentException("文件名无效");
        String lower = name.toLowerCase(java.util.Locale.ROOT);
        if (music) {
            if (!lower.endsWith(".mp3") && !lower.endsWith(".m4a") &&
                !lower.endsWith(".ogg") && !lower.endsWith(".wav"))
                throw new IllegalArgumentException("请选择 MP3、M4A、OGG 或 WAV");
        } else if (!lower.endsWith(".txt") && !lower.endsWith(".epub"))
            throw new IllegalArgumentException("请选择TXT或EPUB");
        for (int i = 0; i < name.length(); i++) {
            char c = name.charAt(i);
            if (Character.isISOControl(c) || "/\\:<>|\"?*".indexOf(c) >= 0)
                throw new IllegalArgumentException("文件名无效");
        }
    }

    static String displayTitle(String tag, String fallback) {
        if (tag == null) return fallback;
        tag = tag.trim();
        if (tag.length() == 0 || tag.length() > 150) return fallback;
        for (int i = 0; i < tag.length(); i++)
            if (Character.isISOControl(tag.charAt(i))) return fallback;
        return tag;
    }

    // Metadata is optional. Read the already validated local copy, never a URI from the tags.
    private static String musicTitle(File file, String fallback) {
        try (FileInputStream stream = new FileInputStream(file)) {
            MediaMetadataRetriever tags = new MediaMetadataRetriever();
            try {
                tags.setDataSource(stream.getFD());
                return displayTitle(tags.extractMetadata(MediaMetadataRetriever.METADATA_KEY_TITLE), fallback);
            } finally { tags.release(); }
        } catch (Exception ignored) { return fallback; }
    }

    private static void source(MediaPlayer player, File file) throws IOException {
        FileInputStream stream = new FileInputStream(file);
        try { player.setDataSource(stream.getFD()); }
        finally { stream.close(); }
    }

    private static PianoDecoder decoder;
    public static synchronized void startBroadcast(String position) {
        stopBroadcast();
        decoder = new PianoDecoder(song, Long.parseLong(position) * 1000L);
        decoder.start();
    }
    public static synchronized void stopBroadcast() {
        if (decoder != null) {
            decoder.cancelled = true;
            decoder.interrupt();
            decoder = null;
        }
    }
    public static synchronized String broadcastFrame() {
        return decoder == null ? null : decoder.frames.poll();
    }

    // Decodes only the private song. The game thread polls complete 80 ms mono PCM blocks.
    static final class PianoDecoder extends Thread {
        final File file;
        final long startUs;
        final ArrayBlockingQueue<String> frames = new ArrayBlockingQueue<String>(8);
        volatile boolean cancelled;
        final byte[] mono = new byte[3840];
        int used, phase, sum, count;

        PianoDecoder(File file, long startUs) {
            super("Piano PCM");
            this.file = file;
            this.startUs = startUs;
        }
        private void emit() throws InterruptedException {
            frames.put(Base64.encodeToString(mono, Base64.NO_WRAP));
            used = 0;
        }
        void samples(ByteBuffer pcm, int rate, int channels, long timeUs) throws Exception {
            if (rate < 8000 || rate > 192000 || channels < 1 || channels > 2) throw new IOException();
            pcm.order(ByteOrder.LITTLE_ENDIAN);
            int skip = (int)Math.min(pcm.remaining() / (2 * channels), Math.max(0L, startUs - timeUs) * rate / 1000000L);
            pcm.position(pcm.position() + skip * 2 * channels);
            while (pcm.remaining() >= 2 * channels && !cancelled) {
                int value = pcm.getShort();
                if (channels == 2) value = (value + pcm.getShort()) / 2;
                sum += value;
                count++;
                phase += 24000;
                while (phase >= rate) {
                    int sample = count > 0 ? sum / count : value;
                    count = sum = 0;
                    phase -= rate;
                    mono[used++] = (byte)sample;
                    mono[used++] = (byte)(sample >> 8);
                    if (used == mono.length) emit();
                }
            }
        }
        public void run() {
            MediaExtractor input = null;
            MediaCodec codec = null;
            try {
                input = new MediaExtractor();
                FileInputStream stream = new FileInputStream(file);
                try { input.setDataSource(stream.getFD()); }
                finally { stream.close(); }
                MediaFormat format = null;
                for (int i = 0; i < input.getTrackCount(); i++) {
                    MediaFormat candidate = input.getTrackFormat(i);
                    if (candidate.getString(MediaFormat.KEY_MIME).startsWith("audio/")) {
                        input.selectTrack(i);
                        format = candidate;
                        break;
                    }
                }
                if (format == null) throw new IOException();
                if (startUs > 0) input.seekTo(startUs, MediaExtractor.SEEK_TO_PREVIOUS_SYNC);
                codec = MediaCodec.createDecoderByType(format.getString(MediaFormat.KEY_MIME));
                codec.configure(format, null, null, 0);
                codec.start();
                ByteBuffer[] ins = codec.getInputBuffers(), outs = codec.getOutputBuffers();
                MediaCodec.BufferInfo info = new MediaCodec.BufferInfo();
                boolean ended = false;
                while (!cancelled) {
                    int in = ended ? -1 : codec.dequeueInputBuffer(10000);
                    if (in >= 0) {
                        ins[in].clear();
                        int n = input.readSampleData(ins[in], 0);
                        if (n < 0) {
                            codec.queueInputBuffer(in, 0, 0, 0, MediaCodec.BUFFER_FLAG_END_OF_STREAM);
                            ended = true;
                        } else {
                            codec.queueInputBuffer(in, 0, n, input.getSampleTime(), 0);
                            input.advance();
                        }
                    }
                    int out = codec.dequeueOutputBuffer(info, 10000);
                    if (out == MediaCodec.INFO_OUTPUT_FORMAT_CHANGED) {
                        format = codec.getOutputFormat();
                        if (format.containsKey("pcm-encoding") && format.getInteger("pcm-encoding") != 2)
                            throw new IOException();
                    } else if (out == MediaCodec.INFO_OUTPUT_BUFFERS_CHANGED) outs = codec.getOutputBuffers();
                    else if (out >= 0) {
                        try {
                            if (info.size > 0) {
                                ByteBuffer pcm = outs[out];
                                pcm.clear();
                                pcm.limit(info.offset + info.size);
                                pcm.position(info.offset);
                                samples(pcm, format.getInteger(MediaFormat.KEY_SAMPLE_RATE),
                                        format.getInteger(MediaFormat.KEY_CHANNEL_COUNT), info.presentationTimeUs);
                            }
                        } finally { codec.releaseOutputBuffer(out, false); }
                        if ((info.flags & MediaCodec.BUFFER_FLAG_END_OF_STREAM) != 0) break;
                    }
                }
                if (!cancelled && used > 0) {
                    java.util.Arrays.fill(mono, used, mono.length, (byte)0);
                    emit();
                }
            } catch (Exception e) {
                if (!cancelled) { frames.clear(); frames.offer("!"); }
            } finally {
                if (codec != null) try { codec.release(); } catch (Exception ignored) { }
                if (input != null) input.release();
            }
        }
    }

    private static MediaPlayer player;
    // Stopped, preparing, playing, paused, failed. Late callbacks may only affect their own player.
    private static volatile int playback;
    public static int pianoState() { return playback; }
    public static synchronized int pianoPosition() {
        if (playback != 2 && playback != 3) return 0;
        try { return Math.max(0, player.getCurrentPosition()); }
        catch (IllegalStateException ended) { return 0; }
    }
    public static synchronized int pianoDuration() {
        if (playback == 2 || playback == 3) {
            try { return Math.max(0, player.getDuration()); }
            catch (IllegalStateException ended) { return 0; }
        }
        return library == null ? 0 : library.getInt("duration", 0);
    }
    public static synchronized void stopPiano() {
        stopBroadcast();
        MediaPlayer old = player;
        player = null;
        playback = 0;
        if (old != null) old.release();
    }
    private static synchronized void failed(MediaPlayer p) {
        if (p == player) { stopPiano(); playback = 4; }
    }
    private static final class Listener implements MediaPlayer.OnPreparedListener,
            MediaPlayer.OnCompletionListener, MediaPlayer.OnErrorListener {
        public void onPrepared(MediaPlayer p) {
            synchronized (CodexDocumentPicker.class) {
                if (p == player && playback == 1) {
                    try { p.start(); playback = 2; }
                    catch (Exception e) { failed(p); }
                }
            }
        }
        public void onCompletion(MediaPlayer p) {
            synchronized (CodexDocumentPicker.class) { if (p == player) stopPiano(); }
        }
        public boolean onError(MediaPlayer p, int what, int extra) { failed(p); return true; }
    }
    public static synchronized void pausePiano() {
        stopBroadcast();
        try {
            if (playback == 1) stopPiano();
            else if (playback == 2) { player.pause(); playback = 3; }
        } catch (Exception e) { failed(player); }
    }
    public static synchronized void playPiano(String volume) {
        try {
            if (playback == 3) { player.start(); playback = 2; return; }
            stopPiano();
            player = new MediaPlayer();
            source(player, song);
            float gain = Math.max(0f, Math.min(Float.parseFloat(volume), 1f));
            player.setVolume(gain, gain);
            Listener listener = new Listener();
            player.setOnPreparedListener(listener);
            player.setOnCompletionListener(listener);
            player.setOnErrorListener(listener);
            playback = 1;
            player.prepareAsync();
        } catch (Exception e) { failed(player); }
    }
}
