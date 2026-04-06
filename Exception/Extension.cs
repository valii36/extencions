
namespace exception
{
    public static class Extension 
    {
        public static bool IsHiglyRated(this Movie movie)
        {
            
            return movie.AverageRating > 10;
        }
        public static bool IsLongMovie(this Movie movie)
        { 
            return movie.Duraction > 120;
        }
    }
}
