
using System;
using System.Collections.Generic;
using System.Globalization;

// 1. Common Booking Request
class BookingRequest
{
    public string EmployeeId { get; set; }
    public string HotelCode { get; set; }
    public DateOnly CheckIn { get; set; }
    public int Nights { get; set; }
    public string RoomType { get; set; }
    public decimal Amount { get; set; }
}

// 2. Common Booking Response
class BookingResponse
{
    public bool Success { get; set; }
    public string Reference { get; set; }
    public decimal Amount { get; set; }
    public string Message { get; set; }
}

// 3. Common Provider Interface
interface IHotelBookingProvider
{
    BookingResponse BookHotel(BookingRequest request);
}

// 4. Internal Hotel Provider
class InternalProvider : IHotelBookingProvider
{
    public BookingResponse BookHotel(BookingRequest request)
    {
        return new BookingResponse
        {
            Success = true,
            Reference = "INT" + Guid.NewGuid().ToString("N")[..6].ToUpper(),
            Amount = request.Amount,
            Message = "Internal hotel booking successful"
        };
    }
}

// 5. Legacy Provider Request
class LegacyRequest
{
    public string CustomerReference { get; set; }
    public string PropertyReference { get; set; }
    public string ArrivalDate { get; set; }
    public string DepartureDate { get; set; }
    public string RoomClass { get; set; }
    public int Charge { get; set; }
}

// 6. Legacy Provider Response
class LegacyResponse
{
    public int ResultCode { get; set; }
    public string ConfirmationNumber { get; set; }
    public int ChargedAmount { get; set; }
}

// 7. Legacy Provider (External System)
class LegacyHotelProvider
{
    public LegacyResponse MakeReservation(LegacyRequest request)
    {
        // Diagnostic information
        Console.WriteLine("\n--- Legacy Provider Received ---");
        Console.WriteLine($"Customer: {request.CustomerReference}");
        Console.WriteLine($"Hotel: {request.PropertyReference}");
        Console.WriteLine($"Arrival: {request.ArrivalDate}");
        Console.WriteLine($"Departure: {request.DepartureDate}");
        Console.WriteLine($"Room: {request.RoomClass}");
        Console.WriteLine($"Charge: {request.Charge} paise");

        if (request.PropertyReference != "H101" &&
            request.PropertyReference != "H102")
        {
            return new LegacyResponse { ResultCode = 2 };
        }

        if (request.PropertyReference == "H102")
        {
            return new LegacyResponse { ResultCode = 1 };
        }

        if (request.RoomClass != "STD" &&
            request.RoomClass != "DLX")
        {
            return new LegacyResponse { ResultCode = 2 };
        }

        return new LegacyResponse
        {
            ResultCode = 0,
            ConfirmationNumber = "LEG" +
                Guid.NewGuid().ToString("N")[..6].ToUpper(),
            ChargedAmount = request.Charge
        };
    }
}

// 8. Adapter Class
class LegacyHotelAdapter : IHotelBookingProvider
{
    private readonly LegacyHotelProvider legacy;

    public LegacyHotelAdapter(LegacyHotelProvider provider)
    {
        legacy = provider;
    }

    public BookingResponse BookHotel(BookingRequest request)
    {
        // Convert application request into legacy request

        DateOnly checkOut = request.CheckIn.AddDays(request.Nights);

        LegacyRequest legacyRequest = new LegacyRequest
        {
            CustomerReference = request.EmployeeId,
            PropertyReference = request.HotelCode,

            ArrivalDate = request.CheckIn.ToString("yyyyMMdd"),
            DepartureDate = checkOut.ToString("yyyyMMdd"),

            RoomClass = request.RoomType == "Standard" ? "STD" : "DLX",

            Charge = checked((int)(request.Amount * 100))
        };

        // Call legacy provider
        LegacyResponse result = legacy.MakeReservation(legacyRequest);

        // Convert legacy response into common response

        if (result.ResultCode == 0)
        {
            return new BookingResponse
            {
                Success = true,
                Reference = result.ConfirmationNumber,
                Amount = result.ChargedAmount / 100m,
                Message = "Legacy hotel booking successful"
            };
        }

        return new BookingResponse
        {
            Success = false,
            Reference = "N/A",
            Amount = 0,
            Message = result.ResultCode == 1
                ? "Hotel is unavailable"
                : "Invalid provider request"
        };
    }
}

// 9. Main Booking Service
class BookingService
{
    private readonly IHotelBookingProvider provider;

    public BookingService(IHotelBookingProvider provider)
    {
        this.provider = provider;
    }

    public BookingResponse Book(BookingRequest request)
    {
        return provider.BookHotel(request);
    }
}

// 10. Main Program
class Program
{
    static List<(string Provider, BookingRequest Request,
        BookingResponse Response)> history = new();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== TRAVEL DESK =====");
            Console.WriteLine("1. Book using Internal Provider");
            Console.WriteLine("2. Book using Legacy Provider");
            Console.WriteLine("3. Display Booking History");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    StartBooking("Internal");
                    break;

                case "2":
                    StartBooking("Legacy");
                    break;

                case "3":
                    DisplayHistory();
                    break;

                case "4":
                    Console.WriteLine("Thank you for using TravelDesk!");
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static void StartBooking(string providerName)
    {
        Console.WriteLine("\n--- Enter Booking Details ---");

        Console.Write("Employee ID: ");
        string employee = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Hotel Code: ");
        string hotel = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Check-in Date (yyyy-MM-dd): ");
        string dateInput = Console.ReadLine();

        if (!DateOnly.TryParseExact(dateInput, "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateOnly date))
        {
            Console.WriteLine("Invalid check-in date!");
            return;
        }

        Console.Write("Number of Nights: ");
        if (!int.TryParse(Console.ReadLine(), out int nights) ||
            nights < 1 || nights > 30)
        {
            Console.WriteLine("Nights must be between 1 and 30.");
            return;
        }

        Console.Write("Room Type (Standard/Deluxe): ");
        string room = Console.ReadLine()?.Trim() ?? "";

        if (room != "Standard" && room != "Deluxe")
        {
            Console.WriteLine("Invalid room type!");
            return;
        }

        Console.Write("Total Amount (INR): ");
        if (!decimal.TryParse(Console.ReadLine(),
            NumberStyles.Number,
            CultureInfo.InvariantCulture, out decimal amount) ||
            amount <= 0 || amount > 100000 ||
            decimal.Round(amount, 2) != amount)
        {
            Console.WriteLine("Invalid amount!");
            return;
        }

        if (string.IsNullOrWhiteSpace(employee) ||
            string.IsNullOrWhiteSpace(hotel))
        {
            Console.WriteLine("Employee ID and Hotel Code are required.");
            return;
        }

        BookingRequest request = new BookingRequest
        {
            EmployeeId = employee,
            HotelCode = hotel,
            CheckIn = date,
            Nights = nights,
            RoomType = room,
            Amount = amount
        };

        // Select provider at composition layer
        IHotelBookingProvider selectedProvider;

        if (providerName == "Internal")
        {
            selectedProvider = new InternalProvider();
        }
        else
        {
            selectedProvider = new LegacyHotelAdapter(
                new LegacyHotelProvider());
        }

        // Same booking workflow for both providers
        BookingService service = new BookingService(selectedProvider);

        BookingResponse response = service.Book(request);

        // Display common response
        Console.WriteLine("\n--- Booking Result ---");
        Console.WriteLine($"Status: {(response.Success ? "Success" : "Failed")}");
        Console.WriteLine($"Reference: {response.Reference}");
        Console.WriteLine($"Amount: INR {response.Amount:F2}");
        Console.WriteLine($"Message: {response.Message}");

        // Store only successful bookings
        if (response.Success)
        {
            history.Add((providerName, request, response));
        }
    }

    static void DisplayHistory()
    {
        Console.WriteLine("\n===== BOOKING HISTORY =====");

        if (history.Count == 0)
        {
            Console.WriteLine("No successful bookings found.");
            return;
        }

        foreach (var item in history)
        {
            Console.WriteLine("\nProvider: " + item.Provider);
            Console.WriteLine("Employee: " + item.Request.EmployeeId);
            Console.WriteLine("Hotel: " + item.Request.HotelCode);
            Console.WriteLine("Reference: " + item.Response.Reference);
            Console.WriteLine("Amount: INR " + item.Response.Amount.ToString("F2"));
            Console.WriteLine("Status: Successful");
        }
    }
}
