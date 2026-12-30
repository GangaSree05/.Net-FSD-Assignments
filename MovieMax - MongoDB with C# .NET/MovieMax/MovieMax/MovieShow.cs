
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace MovieMaxConsoleApp
{
    public class MovieShow
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string ShowId { get; set; } = "";

        public string MovieName { get; set; } = "";

        public string Genre { get; set; } = "";

        public string Language { get; set; } = "";

        public double TicketPrice { get; set; }

        public int TotalSeats { get; set; }

        public int AvailableSeats { get; set; }

        public string ShowTime { get; set; } = "";

        public bool Active { get; set; }

        public Theatre Theatre { get; set; } = new();

        public List<string> Facilities { get; set; } = new();
    }
}
