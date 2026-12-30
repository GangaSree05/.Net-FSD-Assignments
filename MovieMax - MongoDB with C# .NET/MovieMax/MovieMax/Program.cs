
using MongoDB.Driver;

namespace MovieMaxConsoleApp
{
    class Program
    {
        static IMongoCollection<MovieShow> collection = null!;

        static void Main(string[] args)
        {
            try
            {
                string connectionString = "mongodb://localhost:27017";

                MongoClient client = new MongoClient(connectionString);

                IMongoDatabase database =
                    client.GetDatabase("moviemax_db");

                collection =
                    database.GetCollection<MovieShow>("showtimes");

                Console.WriteLine("MongoDB Connected Successfully!");

                int choice;

                do
                {
                    Console.WriteLine("\n===========================================");
                    Console.WriteLine(" MOVIEMAX - CINEMA MANAGEMENT SYSTEM");
                    Console.WriteLine("===========================================");
                    Console.WriteLine("1. Add a new movie show");
                    Console.WriteLine("2. Display all movie shows");
                    Console.WriteLine("3. Search show by Show ID");
                    Console.WriteLine("4. Search movies by genre");
                    Console.WriteLine("5. Search movies by language");
                    Console.WriteLine("6. Search movies by ticket price range");
                    Console.WriteLine("7. Display available movie shows");
                    Console.WriteLine("8. Update ticket price");
                    Console.WriteLine("9. Book movie tickets");
                    Console.WriteLine("10. Cancel booked tickets");
                    Console.WriteLine("11. Delete a movie show");
                    Console.WriteLine("12. Sort movies by ticket price");
                    Console.WriteLine("13. Display unique movie genres");
                    Console.WriteLine("0. Exit");
                    Console.WriteLine("===========================================");

                    Console.Write("Enter your choice: ");

                    if (!int.TryParse(Console.ReadLine(), out choice))
                    {
                        Console.WriteLine("Invalid input!");
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            AddMovieShow();
                            break;

                        case 2:
                            DisplayAllShows();
                            break;

                        case 3:
                            SearchByShowId();
                            break;

                        case 4:
                            SearchByGenre();
                            break;

                        case 5:
                            SearchByLanguage();
                            break;

                        case 6:
                            SearchByPriceRange();
                            break;

                        case 7:
                            DisplayAvailableShows();
                            break;

                        case 8:
                            UpdateTicketPrice();
                            break;

                        case 9:
                            BookTickets();
                            break;

                        case 10:
                            CancelTickets();
                            break;

                        case 11:
                            DeleteMovieShow();
                            break;

                        case 12:
                            SortMovies();
                            break;

                        case 13:
                            DisplayUniqueGenres();
                            break;

                        case 0:
                            Console.WriteLine("Thank you for using MovieMax!");
                            break;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }

                } while (choice != 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // Helper method to display one movie show
        static void DisplayMovie(MovieShow movie)
        {
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine("Show ID       : " + movie.ShowId);
            Console.WriteLine("Movie Name    : " + movie.MovieName);
            Console.WriteLine("Genre         : " + movie.Genre);
            Console.WriteLine("Language      : " + movie.Language);
            Console.WriteLine("Ticket Price  : Rs. " + movie.TicketPrice);
            Console.WriteLine("Total Seats   : " + movie.TotalSeats);
            Console.WriteLine("Available     : " + movie.AvailableSeats);
            Console.WriteLine("Show Time     : " + movie.ShowTime);
            Console.WriteLine("Active        : " + movie.Active);
            Console.WriteLine("Theatre       : " + movie.Theatre.Name);
            Console.WriteLine("Screen Number : " + movie.Theatre.ScreenNumber);
            Console.WriteLine("Facilities    : " + string.Join(", ", movie.Facilities));
        }

        // TASK 1 - Add a new movie show
        static void AddMovieShow()
        {
            MovieShow movie = new MovieShow();

            Console.Write("Enter Show ID: ");
            movie.ShowId = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(movie.ShowId))
            {
                Console.WriteLine("Show ID cannot be empty!");
                return;
            }

            var existing = collection.Find(
                x => x.ShowId == movie.ShowId
            ).FirstOrDefault();

            if (existing != null)
            {
                Console.WriteLine("Show ID already exists!");
                return;
            }

            Console.Write("Enter Movie Name: ");
            movie.MovieName = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(movie.MovieName))
            {
                Console.WriteLine("Movie name cannot be empty!");
                return;
            }

            Console.Write("Enter Genre: ");
            movie.Genre = Console.ReadLine() ?? "";

            Console.Write("Enter Language: ");
            movie.Language = Console.ReadLine() ?? "";

            Console.Write("Enter Ticket Price: ");

            if (!double.TryParse(Console.ReadLine(), out double price)
                || price <= 0)
            {
                Console.WriteLine("Invalid ticket price!");
                return;
            }

            movie.TicketPrice = price;

            Console.Write("Enter Total Seats: ");

            if (!int.TryParse(Console.ReadLine(), out int totalSeats)
                || totalSeats <= 0)
            {
                Console.WriteLine("Invalid total seats!");
                return;
            }

            movie.TotalSeats = totalSeats;

            Console.Write("Enter Available Seats: ");

            if (!int.TryParse(Console.ReadLine(), out int availableSeats)
                || availableSeats < 0 || availableSeats > totalSeats)
            {
                Console.WriteLine("Invalid available seats!");
                return;
            }

            movie.AvailableSeats = availableSeats;

            Console.Write("Enter Show Time: ");
            movie.ShowTime = Console.ReadLine() ?? "";

            Console.Write("Is Show Active? (true/false): ");

            if (!bool.TryParse(Console.ReadLine(), out bool active))
            {
                Console.WriteLine("Invalid active status!");
                return;
            }

            movie.Active = active;

            Console.Write("Enter Theatre Name: ");
            movie.Theatre.Name = Console.ReadLine() ?? "";

            Console.Write("Enter Screen Number: ");

            if (!int.TryParse(Console.ReadLine(), out int screen)
                || screen <= 0)
            {
                Console.WriteLine("Invalid screen number!");
                return;
            }

            movie.Theatre.ScreenNumber = screen;

            Console.Write("Enter Facilities (comma separated): ");

            movie.Facilities = (Console.ReadLine() ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();

            collection.InsertOne(movie);

            Console.WriteLine("Movie show added successfully!");
        }

        // TASK 2 - Display all movie shows
        static void DisplayAllShows()
        {
            var movies = collection.Find(
                Builders<MovieShow>.Filter.Empty
            ).ToList();

            if (movies.Count == 0)
            {
                Console.WriteLine("No movie shows found!");
                return;
            }

            foreach (var movie in movies)
            {
                DisplayMovie(movie);
            }
        }

        // TASK 3 - Search by Show ID
        static void SearchByShowId()
        {
            Console.Write("Enter Show ID: ");
            string id = Console.ReadLine() ?? "";

            var movie = collection.Find(
                x => x.ShowId == id
            ).FirstOrDefault();

            if (movie == null)
            {
                Console.WriteLine("Show not found!");
                return;
            }

            DisplayMovie(movie);
        }

        // TASK 4 - Search by genre
        static void SearchByGenre()
        {
            Console.Write("Enter Genre: ");
            string genre = Console.ReadLine() ?? "";

            var movies = collection.Find(
                x => x.Genre.ToLower() == genre.ToLower()
            ).ToList();

            if (movies.Count == 0)
            {
                Console.WriteLine("No movies found in this genre!");
                return;
            }

            foreach (var movie in movies)
            {
                DisplayMovie(movie);
            }
        }

        // TASK 5 - Search by language
        static void SearchByLanguage()
        {
            Console.Write("Enter Language: ");
            string language = Console.ReadLine() ?? "";

            var movies = collection.Find(
                x => x.Language.ToLower() == language.ToLower()
            ).ToList();

            if (movies.Count == 0)
            {
                Console.WriteLine("No movies found in this language!");
                return;
            }

            foreach (var movie in movies)
            {
                DisplayMovie(movie);
            }
        }

        // TASK 6 - Search by ticket price range
        static void SearchByPriceRange()
        {
            Console.Write("Enter Minimum Price: ");

            if (!double.TryParse(Console.ReadLine(), out double min))
            {
                Console.WriteLine("Invalid minimum price!");
                return;
            }

            Console.Write("Enter Maximum Price: ");

            if (!double.TryParse(Console.ReadLine(), out double max))
            {
                Console.WriteLine("Invalid maximum price!");
                return;
            }

            if (min < 0 || max < 0 || min > max)
            {
                Console.WriteLine("Invalid price range!");
                return;
            }

            var filter = Builders<MovieShow>.Filter.And(
                Builders<MovieShow>.Filter.Gte(x => x.TicketPrice, min),
                Builders<MovieShow>.Filter.Lte(x => x.TicketPrice, max)
            );

            var movies = collection.Find(filter).ToList();

            if (movies.Count == 0)
            {
                Console.WriteLine("No movies found in this price range!");
                return;
            }

            foreach (var movie in movies)
            {
                DisplayMovie(movie);
            }
        }

        // TASK 7 - Display available movie shows
        static void DisplayAvailableShows()
        {
            var filter = Builders<MovieShow>.Filter.And(
                Builders<MovieShow>.Filter.Eq(x => x.Active, true),
                Builders<MovieShow>.Filter.Gt(x => x.AvailableSeats, 0)
            );

            var movies = collection.Find(filter).ToList();

            if (movies.Count == 0)
            {
                Console.WriteLine("No available shows!");
                return;
            }

            foreach (var movie in movies)
            {
                DisplayMovie(movie);
            }
        }

        // TASK 8 - Update ticket price
        static void UpdateTicketPrice()
        {
            Console.Write("Enter Show ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Enter New Ticket Price: ");

            if (!double.TryParse(Console.ReadLine(), out double price)
                || price <= 0)
            {
                Console.WriteLine("Invalid ticket price!");
                return;
            }

            var filter = Builders<MovieShow>.Filter.Eq(
                x => x.ShowId, id
            );

            var update = Builders<MovieShow>.Update.Set(
                x => x.TicketPrice, price
            );

            var result = collection.UpdateOne(filter, update);

            if (result.MatchedCount == 0)
            {
                Console.WriteLine("Show not found!");
            }
            else
            {
                Console.WriteLine("Ticket price updated successfully!");
            }
        }

        // TASK 9 - Book movie tickets
        static void BookTickets()
        {
            Console.Write("Enter Show ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Enter Number of Tickets: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity)
                || quantity <= 0)
            {
                Console.WriteLine("Invalid ticket quantity!");
                return;
            }

            var filter = Builders<MovieShow>.Filter.And(
                Builders<MovieShow>.Filter.Eq(x => x.ShowId, id),
                Builders<MovieShow>.Filter.Eq(x => x.Active, true),
                Builders<MovieShow>.Filter.Gte(x => x.AvailableSeats, quantity)
            );

            var update = Builders<MovieShow>.Update.Inc(
                x => x.AvailableSeats, -quantity
            );

            var result = collection.UpdateOne(filter, update);

            if (result.ModifiedCount == 0)
            {
                var movie = collection.Find(
                    x => x.ShowId == id
                ).FirstOrDefault();

                if (movie == null)
                    Console.WriteLine("Show not found!");
                else if (!movie.Active)
                    Console.WriteLine("Show is inactive!");
                else
                    Console.WriteLine("Insufficient seats available!");

                return;
            }

            var bookedMovie = collection.Find(
                x => x.ShowId == id
            ).FirstOrDefault()!;

            double totalAmount = bookedMovie.TicketPrice * quantity;

            Console.WriteLine("\n========== BOOKING DETAILS ==========");
            Console.WriteLine("Movie: " + bookedMovie.MovieName);
            Console.WriteLine("Ticket Price: Rs. " + bookedMovie.TicketPrice);
            Console.WriteLine("Number of Tickets: " + quantity);
            Console.WriteLine("Total Booking Amount: Rs. " + totalAmount);
            Console.WriteLine("Remaining Seats: " + bookedMovie.AvailableSeats);
            Console.WriteLine("Booking Successful!");
        }

        // TASK 10 - Cancel booked tickets
        static void CancelTickets()
        {
            Console.Write("Enter Show ID: ");
            string id = Console.ReadLine() ?? "";

            Console.Write("Enter Number of Tickets to Cancel: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity)
                || quantity <= 0)
            {
                Console.WriteLine("Invalid cancellation quantity!");
                return;
            }

            var filter = Builders<MovieShow>.Filter.And(
                Builders<MovieShow>.Filter.Eq(x => x.ShowId, id),
                Builders<MovieShow>.Filter.Lte(
                    x => x.AvailableSeats,
                    int.MaxValue - quantity
                ),
                Builders<MovieShow>.Filter.Where(
                    x => x.AvailableSeats <= x.TotalSeats - quantity
                )
            );

            var update = Builders<MovieShow>.Update.Inc(
                x => x.AvailableSeats, quantity
            );

            var result = collection.UpdateOne(filter, update);

            if (result.ModifiedCount == 0)
            {
                var movie = collection.Find(
                    x => x.ShowId == id
                ).FirstOrDefault();

                if (movie == null)
                    Console.WriteLine("Show not found!");
                else
                    Console.WriteLine("Cancellation exceeds total seat capacity!");

                return;
            }

            var updatedMovie = collection.Find(
                x => x.ShowId == id
            ).FirstOrDefault()!;

            Console.WriteLine("Tickets cancelled successfully!");
            Console.WriteLine("Remaining Available Seats: " +
                              updatedMovie.AvailableSeats);
        }

        // TASK 11 - Delete a movie show
        static void DeleteMovieShow()
        {
            Console.Write("Enter Show ID: ");
            string id = Console.ReadLine() ?? "";

            var movie = collection.Find(
                x => x.ShowId == id
            ).FirstOrDefault();

            if (movie == null)
            {
                Console.WriteLine("Show not found!");
                return;
            }

            Console.Write("Are you sure you want to delete? (yes/no): ");
            string confirmation = Console.ReadLine() ?? "";

            if (confirmation.ToLower() != "yes")
            {
                Console.WriteLine("Deletion cancelled!");
                return;
            }

            var result = collection.DeleteOne(
                x => x.ShowId == id
            );

            if (result.DeletedCount > 0)
                Console.WriteLine("Movie show deleted successfully!");
            else
                Console.WriteLine("Deletion failed!");
        }

        // TASK 12 - Sort movies by ticket price
        static void SortMovies()
        {
            Console.WriteLine("1. Ascending Order");
            Console.WriteLine("2. Descending Order");

            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            List<MovieShow> movies;

            if (choice == 1)
            {
                movies = collection.Find(
                    Builders<MovieShow>.Filter.Empty
                ).SortBy(x => x.TicketPrice).ToList();
            }
            else if (choice == 2)
            {
                movies = collection.Find(
                    Builders<MovieShow>.Filter.Empty
                ).SortByDescending(x => x.TicketPrice).ToList();
            }
            else
            {
                Console.WriteLine("Invalid choice!");
                return;
            }

            foreach (var movie in movies)
            {
                DisplayMovie(movie);
            }
        }

        // TASK 13 - Display unique movie genres

        static void DisplayUniqueGenres()
        {
            var genres = collection.Distinct<string>(
                "genre",
                Builders<MovieShow>.Filter.Empty
            ).ToList();

            Console.WriteLine("\nUnique Movie Genres:");

            if (genres.Count == 0)
            {
                Console.WriteLine("No genres found!");
                return;
            }

            foreach (var genre in genres)
            {
                Console.WriteLine(genre);
            }
        }

    }
}
