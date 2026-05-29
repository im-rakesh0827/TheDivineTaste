using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly IDbConnection _dbConnection;
        private readonly ILogger<BookingService> _logger;

        public BookingService(IDbConnection dbConnection, ILogger<BookingService> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }

        // public async Task<List<Booking>> GetAllBooking()
        // {
        //     try
        //     {
        //         var sql = @"SELECT 
        //                         Id,
        //                         Name,
        //                         Email,
        //                         Phone,
        //                         CONVERT(varchar(10), Date, 120) AS Date,
        //                         CONVERT(varchar(5), Time, 108) AS Time,
        //                         People,
        //                         Message,
        //                         CreatedAt,
        //                         IsApproved
        //                     FROM tbl_Booking
        //                     ORDER BY Id DESC";

        //         var results = await _dbConnection.QueryAsync<Booking>(sql);

        //         return results.ToList();
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error fetching all bookings");
        //         return new List<Booking>();
        //     }
        // }


        // public async Task<List<Booking>> GetAllBooking()
        // {
        //     try
        //     {
        //         var results = await _dbConnection.QueryAsync<Booking>(
        //             "sp_GetAllBookings",
        //             commandType: CommandType.StoredProcedure
        //         );
        //         return results.ToList();
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error fetching all bookings");
        //         return new List<Booking>();
        //     }
        // }



        public async Task<List<Booking>> GetAllBooking()
{
    try
    {
        var bookings = await _dbConnection.QueryAsync<Booking>(
            "sp_GetAllBookings",
            commandType: CommandType.StoredProcedure);

        return bookings.ToList();
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error fetching bookings");
        throw;
    }
}


        public async Task<(bool Success, string? Message)> CreateBookingAsync(Booking request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(request.Name) ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.Phone) ||
                    string.IsNullOrWhiteSpace(request.Date) ||
                    string.IsNullOrWhiteSpace(request.Time) ||
                    request.People <= 0)
                {
                    return (false, "Invalid booking request data");
                }

                // Parse date
                if (!DateTime.TryParse(request.Date, out var bookingDate))
                    return (false, "Invalid date format. Use YYYY-MM-DD");

                // Parse time
                if (!TimeSpan.TryParse(request.Time, out var bookingTime))
                    return (false, "Invalid time format. Use HH:mm");

                _logger.LogInformation("Booking request received: {Name}, {Email}, {Date}, {Time}",
                    request.Name, request.Email, bookingDate.ToShortDateString(), bookingTime);

                var sql = @"
                    INSERT INTO tbl_Booking 
                    (Name, Email, Phone, Date, Time, People, Message, CreatedAt, CreatedBy)
                    VALUES 
                    (@Name, @Email, @Phone, @Date, @Time, @People, @Message, GETDATE(), @Name)";

                var parameters = new
                {
                    request.Name,
                    request.Email,
                    request.Phone,
                    Date = bookingDate,
                    Time = bookingTime,
                    request.People,
                    request.Message
                };

                var rows = await _dbConnection.ExecuteAsync(sql, parameters);

                if (rows > 0)
                {
                    _logger.LogInformation("Booking saved successfully for {Name}", request.Name);
                    return (true, "Booking saved successfully");
                }

                return (false, "Failed to save booking");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving booking for {Name}", request.Name);
                return (false, $"An error occurred: {ex.Message}");
            }
        }


         public async Task<(bool Success, string? Message)> SaveContactAsync(Contact contact)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contact.Name) ||
                    string.IsNullOrWhiteSpace(contact.Email) ||
                    string.IsNullOrWhiteSpace(contact.Subject) ||
                    string.IsNullOrWhiteSpace(contact.Message))
                {
                    return (false, "Invalid contact data");
                }

                var sql = @"
                    INSERT INTO tbl_Contact (Name, Email, Subject, Message, CreatedAt)
                    VALUES (@Name, @Email, @Subject, @Message, GETDATE())";

                var parameters = new
                {
                    contact.Name,
                    contact.Email,
                    contact.Subject,
                    contact.Message
                };

                var rows = await _dbConnection.ExecuteAsync(sql, parameters);

                return rows > 0
                    ? (true, "Message sent successfully")
                    : (false, "Failed to save contact details");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving contact details");
                return (false, "An error occurred while saving contact details");
            }
        }
    }
}
