using System;
using System.Diagnostics;

public class SayaMusicTrack {

    private int id;
    public String title;
    private int playCount;

    public SayaMusicTrack(String title) { 

        Debug.Assert(title != null);
        Debug.Assert(title.Length <= 200);
    
        this.title = title;
        Random random = new Random();
        this.id = random.Next(10000, 100000);
        this.playCount = 0;
    }

    public void increasePlayCounting(int count) {

        Debug.Assert(count <= 25000000);
        Debug.Assert(count !< 0);


        this.playCount += count;
    }

    public void PrintTrackDetails() {
        Console.WriteLine($"ID: {this.id}");
        Console.WriteLine($"TITLE: {this.title}");
        Console.WriteLine($"PLAY COUNT: {this.playCount}");
    }

    public int GetplayCount() { 
        return playCount;
    }
}


public class SayaMusicUser {

    private int id;
    public string Username;
    private List<SayaMusicTrack> uploadedTrack;

    public SayaMusicUser(string username) {

        Debug.Assert(username != null);
        Debug.Assert(username.Length <= 200);

        this.uploadedTrack = new List<SayaMusicTrack>();
        this.Username = username;

        Random random = new Random();
        this.id = random.Next(10000, 100000);
        
    }

    public int GetTotalPlayCount(){
        
        int totalPlayCount = 0;

        foreach (var track in uploadedTrack) {
            totalPlayCount += track.GetplayCount();
        }

        return totalPlayCount;
    }

    public void AddTrack (SayaMusicTrack track) {
        if (track == null) {
            throw new ArgumentException("apakek");
        }
        uploadedTrack.Add(track);
        
    }

    public void PrintAllTrack() { 
        Console.WriteLine($"USER: {this.Username}");

        foreach (var item in uploadedTrack)
        {
            item.PrintTrackDetails();
            Console.WriteLine();
        }
    }

    public static void Main(string[] args)
    {
        SayaMusicTrack track1 = new SayaMusicTrack("less than zero");
        track1.increasePlayCounting(2000);
        SayaMusicTrack track2 = new SayaMusicTrack("kenangan manis");
        track2.increasePlayCounting(3000);
        SayaMusicTrack track3 = new SayaMusicTrack("kenangan manis");
        track3.increasePlayCounting(3000);
        SayaMusicTrack track4 = new SayaMusicTrack("kenangan manis");
        track4.increasePlayCounting(3000);
        SayaMusicTrack track5 = new SayaMusicTrack("kenangan manis");
        track5.increasePlayCounting(3000);
        SayaMusicTrack track6 = new SayaMusicTrack("kenangan manis");
        track6.increasePlayCounting(3000);
        SayaMusicTrack track7 = new SayaMusicTrack("kenangan manis");
        track7.increasePlayCounting(3000);
        SayaMusicTrack track8 = new SayaMusicTrack("kenangan manis");
        track8.increasePlayCounting(3000);
        SayaMusicTrack track9 = new SayaMusicTrack("kenangan manis");
        track9.increasePlayCounting(3000);
        SayaMusicTrack track10 = new SayaMusicTrack("kenangan manis");
        track10.increasePlayCounting(3000);

        SayaMusicUser user1 = new SayaMusicUser("flq");
        user1.AddTrack(track1);
        user1.AddTrack(track2);
        user1.AddTrack(track3);
        user1.AddTrack(track4);
        user1.AddTrack(track5);
        user1.AddTrack(track6);
        user1.AddTrack(track7);
        user1.AddTrack(track8);
        user1.AddTrack(track9);
        user1.AddTrack(track10);

        user1.PrintAllTrack();

    }


}