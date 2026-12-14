package org.scieport.codex;
import java.io.*;

public final class PickerCoreTests {
    static int checks;
    static void check(boolean ok) { checks++; if(!ok) throw new AssertionError(); }
    static void invalid(String name) {
        try { CodexDocumentPicker.validateName(name); throw new AssertionError(name); }
        catch(IllegalArgumentException expected) { checks++; }
    }
    public static void main(String[] args) throws Exception {
        for(String name:new String[]{"书籍.txt","中文图书.EPUB","a b.txt","1.epub","星空😀.txt"}) {
            CodexDocumentPicker.validateName(name); checks++;
        }
        for(String name:new String[]{null,"",".txt","../书.txt","a/b.txt","a\\b.epub","a:book.txt","book.pdf","book.txt.tmp","a\u0000.txt","a\n.txt","a\u0085.txt","a?.txt"}) invalid(name);
        invalid(new String(new char[151]).replace('\0','a')+".txt");
        byte[] data="测试书籍内容".getBytes("UTF-8");ByteArrayOutputStream out=new ByteArrayOutputStream();
        check(CodexDocumentPicker.copyLimited(new ByteArrayInputStream(data),out,0)==data.length);
        check(java.util.Arrays.equals(data,out.toByteArray()));
        try {CodexDocumentPicker.copyLimited(new ByteArrayInputStream(new byte[0]),out,0);throw new AssertionError();}
        catch(IllegalArgumentException expected){checks++;}
        try {CodexDocumentPicker.copyLimited(new ByteArrayInputStream(data),out,1);throw new AssertionError();}
        catch(InterruptedIOException expected){checks++;}
        final int limit=8*1024*1024;
        OutputStream sink=new OutputStream(){public void write(int b){}public void write(byte[] b,int o,int n){}};
        check(CodexDocumentPicker.copyLimited(new ByteArrayInputStream(new byte[limit]),sink,0)==limit);
        try {CodexDocumentPicker.copyLimited(new ByteArrayInputStream(new byte[limit+1]),sink,0);throw new AssertionError();}
        catch(IllegalArgumentException expected){checks++;}
        for (String name : new String[]{"发如雪弦乐加长版.MP3", "a.m4a", "b.wav", "c.ogg"}) {
            CodexDocumentPicker.validateName(name, true); checks++;
            invalid(name);
        }
        for (String name : new String[]{"../曲.mp3", "a.txt", "b.epub", ".wav", "c.mp3.exe", "c:track.ogg"}) {
            try { CodexDocumentPicker.validateName(name, true); throw new AssertionError(name); }
            catch (IllegalArgumentException expected) { checks++; }
        }
        check(CodexDocumentPicker.displayTitle(" 曲名 ", "track.mp3").equals("曲名"));
        for (String tag : new String[]{null, "  ", "line\nbreak", new String(new char[151]).replace('\0', 'a')})
            check(CodexDocumentPicker.displayTitle(tag, "track.mp3").equals("track.mp3"));
        check(CodexDocumentPicker.pianoPosition() == 0 && CodexDocumentPicker.pianoDuration() == 0);
        CodexDocumentPicker.PianoDecoder decoder = new CodexDocumentPicker.PianoDecoder(null, 1000);
        java.nio.ByteBuffer pcm = java.nio.ByteBuffer.allocate(384).order(java.nio.ByteOrder.LITTLE_ENDIAN);
        for (int i = 0; i < 96; i++) pcm.putShort((short)(i * 10)).putShort((short)(i * 10 + 4));
        pcm.flip();
        decoder.samples(pcm, 48000, 2, 0);
        check(decoder.used == 48 && decoder.frames.remainingCapacity() == 8);
        check(java.nio.ByteBuffer.wrap(decoder.mono).order(java.nio.ByteOrder.LITTLE_ENDIAN).getShort() == 487);
        decoder.samples(java.nio.ByteBuffer.allocate(882), 44100, 1, 2000);
        check(decoder.used == 528);
        String sample = System.getenv("SCIE_PIANO_MP3");
        if (sample != null && !sample.isEmpty()) {
            File track = new File(sample);
            CodexDocumentPicker.validateName(track.getName(), true);
            try (FileInputStream stream = new FileInputStream(track)) {
                ByteArrayOutputStream copy = new ByteArrayOutputStream();
                check(CodexDocumentPicker.copyLimited(stream, copy, 0, true) == track.length());
                check(java.util.Arrays.equals(copy.toByteArray(), java.nio.file.Files.readAllBytes(track.toPath())));
            }
        }
        final int audioLimit = 96*1024*1024;
        for (final int bytes : new int[]{audioLimit, audioLimit + 1}) {
            InputStream generated = new InputStream() {
                int left = bytes;
                public int read() { throw new AssertionError(); }
                public int read(byte[] b, int start, int length) {
                    if (left == 0) return -1;
                    int n = Math.min(left, length); left -= n; return n;
                }
            };
            try { check(CodexDocumentPicker.copyLimited(generated, sink, 0, true) == audioLimit && bytes == audioLimit); }
            catch (IllegalArgumentException expected) { check(bytes > audioLimit); }
        }
        System.out.println("Document picker JVM filename/stream/size/cancel checks passed: "+checks);
    }
}
