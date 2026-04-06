
namespace exception
{
    public class Movie
    {
        public int Id { get; set; }
        public double AverageRating { get; set; }
        public int RatingsCount { get; set; }
        public string Name { get; set; }
        public double Duraction { get; set; }
        public Genre Genre { get; set; }

        private static int idCounter = 0;
        
        public Movie(int id,string name, double duraction,Genre genre)
        {
            this.Id = id;
            this.Name = name;
            this.Duraction = duraction;
            this.Genre = genre;
            AverageRating = 0;
            RatingsCount = 0;


        }
        public void Rate(double rate)
        {
            if (rate < 0 || rate > 10)
            {
                Console.WriteLine("ratinq 0 ile 10 arasinda olmalidir");
                return;
            }
            double totalScore = (AverageRating * RatingsCount) + rate;
            RatingsCount++;
            AverageRating = totalScore / RatingsCount;

            Console.WriteLine($"{Name} yeni reytinq {AverageRating:F1} {RatingsCount}");
                
            }    
        }
        
    }
}
