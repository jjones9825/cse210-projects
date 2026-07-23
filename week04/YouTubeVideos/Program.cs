using System;
using System.Reflection.PortableExecutable;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Cyberpunk 2077 Lo-Fi Beats", "SageNine Music", 2400);
        Video video2 = new Video("The Fall of Thjazi Fang", "Critical Role", 16068);
        Video video3 = new Video("Spirit: Stallion of the Cimarron", "DreamWorks Animation", 5007);
        
        // Comments for Video 1
        Comment comment1 = new Comment("Kerry Eurodyne", "Choom, I needed this.");
        Comment comment2 = new Comment("Johnny Silverhand", "Wake up Samurai, we gotta a city to burn.");
        Comment comment3 = new Comment("V", "Never Fade Away.");

        // Comments for Video 2
        Comment comment4 = new Comment("Liam", "My BROTHER!!!");
        Comment comment5 = new Comment("Laura", "My character just got introduced and now she could DIE!");
        Comment comment6 = new Comment("Travis", "Only Teor is Teor.");
        Comment comment7 = new Comment("Thjazi Fang", "I can still hear the falcon's cry!");

        // Comments for Video 3
        Comment comment8 = new Comment("Spirit", "Sometimes a horse has got to do what a horse has got to do.");
        Comment comment9 = new Comment("Little Creek", "Whooooo-hooooo!");
        Comment comment10 = new Comment("Little Girl", "Bye-bye horsey!");
    
        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);

        video2.AddComment(comment4);
        video2.AddComment(comment5);
        video2.AddComment(comment6);
        video2.AddComment(comment7);

        video3.AddComment(comment8);
        video3.AddComment(comment9);
        video3.AddComment(comment10);

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine("------------Video-----------");
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length(in seconds): {video.GetLength()}");
            Console.WriteLine($"Number of Comments: {video.GetCommentCount()}");
            Console.WriteLine("----------------------------");
            Console.WriteLine("----------Comments----------");
            foreach(Comment comment in video.GetComments())
            {
             Console.WriteLine($"{comment.GetCommenterName()}: {comment.GetCommentText()}"); 
            }
            Console.WriteLine("----------------------------");
        }
    
    }
}