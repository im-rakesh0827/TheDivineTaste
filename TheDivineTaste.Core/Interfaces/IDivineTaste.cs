using System.Threading.Tasks;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Core.Interfaces
{

    public interface IAboutService
    {
        Task<List<AboutInfo>> GetAboutInfoAsync();
        Task<List<AboutUsModel>> GetAboutUsAsync();
        Task<List<Testimonial>> GetAllTestimonialsAsync();
        Task<List<Chef>> GetAllChefsAsync();
        Task<List<GalleryItem>> GetAllGalleryAsync();
    }
    
    public interface IBookingService
    {
        Task<(bool Success, string? Message)> CreateBookingAsync(Booking request);
        Task<List<Booking>> GetAllBooking();
        Task<(bool Success, string? Message)> SaveContactAsync(Contact contact);
    }

    public interface IMenuService
    {
        Task<List<MenuItem>> GetMenuAsync();
        Task<List<SpecialMenuItem>> GetSpecialsAsync();
    }

    public interface IEventService{
        Task<IEnumerable<EventItem>> GetEventsAsync();
    }

}
