using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Infrastructure.Services
{
    public class MenuService : IMenuService
    {
        private readonly IDbConnection _dbConnection;
        private readonly ILogger<MenuService> _logger;

        public MenuService(IDbConnection dbConnection, ILogger<MenuService> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }



        public async Task<List<MenuItem>> GetMenuAsync()
        {
            try
            {
                var sql = @"SELECT * 
                            FROM tbl_MenuItems WHERE IsActive = 1";

                var results = await _dbConnection.QueryAsync<MenuItem>(sql);

                return results.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching menu items");
                return new List<MenuItem>();
            }
        }


        public async Task<List<SpecialMenuItem>> GetSpecialsAsync()
        {
            try
            {
                var sql = @"SELECT * FROM tbl_specialMenu where IsActive=1 ORDER BY DisplayOrder";
                var result = await _dbConnection.QueryAsync<SpecialMenuItem>(sql);
                return result.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load specials");
                return new List<SpecialMenuItem>();
            }
        }

    }

}