using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video();
        Video video2 = new Video();
        Video video3 = new Video();
        Video video4 = new Video();

        video1._title = "Family Guy funniest moments";
        video1._author = "Stewie";
        video1._length = 89;

        Comment comment11 = new Comment("Jack", "I love this show");
        Comment comment12 = new Comment("James", "What is peter doing?");
        Comment comment13 = new Comment("Jill", "That was so funny");

        video1._comment.Add(comment11);
        video1._comment.Add(comment12);
        video1._comment.Add(comment13);
        

        video2._title = "Solo hiking through Nepal";
        video2._author = "Harmen Koek";
        video2._length = 3296;

        Comment comment21 = new Comment("Parker", "You missed the animals");
        Comment comment22 = new Comment("Camile", "What part of Nepal?");
        Comment comment23 = new Comment("Taysen", "Name 11 times");

        video2._comment.Add(comment21);
        video2._comment.Add(comment22);
        video2._comment.Add(comment23);

      
        video3._title = "Hulk's Life is Pain";
        video3._author = "Solid JJ";
        video3._length = 259;

        Comment comment31 = new Comment("Davis", "Im sorry for Hulk");
        Comment comment32 = new Comment("Aisley", "He deserved it");
        Comment comment33 = new Comment("Norman", "I prefer spiderman");

        video3._comment.Add(comment31);
        video3._comment.Add(comment32);
        video3._comment.Add(comment33);

        video4._title = "Rick and Morty | Estate sale";
        video4._author = "Adult Swim";
        video4._length = 164;   

        Comment comment41 = new Comment("Eric", "I have an idea for another episode");
        Comment comment42 = new Comment("Briley", "Why dont they just fight");
        Comment comment43 = new Comment("Mae", "cool concept.");

        video4._comment.Add(comment41);
        video4._comment.Add(comment42);
        video4._comment.Add(comment43);     

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        Console.Clear();
        foreach (Video video in videos)
        {
            Console.WriteLine();
            Console.WriteLine($"'{video._title}' by {video._author}. Lenght: {video._length} seconds, Comments: {video.GetCommentNumber()}");
            foreach (Comment comment in video._comment)
            {
                Console.WriteLine($"    {comment._name}: '{comment._content}'");
            }
        }

    }

}