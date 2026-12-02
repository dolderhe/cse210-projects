using System;

class Program
{
    static void Main(string[] args)
    {
        Video RomeVideo = new Video("The Fall of Rome", "Polymorphism", 1500);
            Comment comment1 = new Comment("Jonathan", "This message is enthralling, I would like to learn more.");
            Comment comment2 = new Comment("Jeremy", "I've never learned about something so interesting");
            Comment comment3 = new Comment("Janice", "If I lived during that time I would have been so scared.");
        

        RomeVideo.AddToList(comment1.FormatComment());
        RomeVideo.AddToList(comment2.FormatComment());
        RomeVideo.AddToList(comment3.FormatComment());

        RomeVideo.PrintVideoInfo();

        Console.WriteLine();

        Video MinecraftVideo = new Video("My Hardcore World", "PewdiePie", 1200);
            Comment comment_1 = new Comment("Henry", "I love you pewdiepie");
            Comment comment_2 = new Comment("Henrica", "I can't even survive for 3 minutes in hardcore.");
            Comment comment_3 = new Comment("Hannah", "Wow, I love your videos");
        
        MinecraftVideo.AddToList(comment_1.FormatComment());
        MinecraftVideo.AddToList(comment_2.FormatComment());
        MinecraftVideo.AddToList(comment_3.FormatComment());
        
        MinecraftVideo.PrintVideoInfo();

        Console.WriteLine();

        Video NatureVideo = new Video("Outdoor Adventures", "Outdoor Boys", 1800);
            Comment _comment1 = new Comment("Bill", "Can you believe what this guy does??");
            Comment _comment2 = new Comment("Bob", "It's crazy how quickly he builds those shelters");
            Comment _comment3 = new Comment("Bosnia", "Wow, I wish I were that cool!");
        
        NatureVideo.AddToList(_comment1.FormatComment());
        NatureVideo.AddToList(_comment2.FormatComment());
        NatureVideo.AddToList(_comment3.FormatComment());

        NatureVideo.PrintVideoInfo();
    }
}