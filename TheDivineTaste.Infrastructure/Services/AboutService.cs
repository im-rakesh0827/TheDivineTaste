using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Infrastructure.Services
{
    public class AboutService : IAboutService
    {
        private readonly IDbConnection _dbConnection;
        private readonly ILogger<AboutService> _logger;

        public AboutService(IDbConnection dbConnection, ILogger<AboutService> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }

        public async Task<List<AboutInfo>> GetAboutInfoAsync()
        {
            try
            {
                var sql = @"SELECT 
                                Id,
                                Description
                            FROM tbl_aboutInfo";

                var results = await _dbConnection.QueryAsync<AboutInfo>(sql);
                return results.AsList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching About Info");
                return new List<AboutInfo>();
            }
        }

        public async Task<List<AboutUsModel>> GetAboutUsAsync()
        {
            try
            {
                var sql = @"SELECT 
                                Id, 
                                Title, 
                                Description, 
                                DisplayOrder
                            FROM tbl_aboutUs
                            ORDER BY DisplayOrder";

                var result = await _dbConnection.QueryAsync<AboutUsModel>(sql);
                return result.AsList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed fetching About Us info");
                return new List<AboutUsModel>();
            }
        }




        public async Task<List<Testimonial>> GetAllTestimonialsAsync()
        {
            try
            {
                var sql = @"SELECT *
                            FROM tbl_Testimonials
                            WHERE IsActive = 1";

                var result = await _dbConnection.QueryAsync<Testimonial>(sql);
                return result.AsList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed fetching About Us info");
                return new List<Testimonial>();
            }
        }



        public async Task<List<Chef>> GetAllChefsAsync()
        {
            try
            {
                var sql = @"SELECT *
                            FROM tbl_Chefs
                            WHERE IsActive = 1";

                var result = await _dbConnection.QueryAsync<Chef>(sql);
                return result.AsList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed fetching About Us info");
                return new List<Chef>();
            }
        }



        public async Task<List<GalleryItem>> GetAllGalleryAsync()
        {
            try
            {
                var sql = @"SELECT *
                            FROM tbl_Gallery
                            WHERE IsActive = 1";

                var result = await _dbConnection.QueryAsync<GalleryItem>(sql);
                return result.AsList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed fetching About Us info");
                return new List<GalleryItem>();
            }
        }

    }
}


