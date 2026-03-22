using System;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Logging;
using TheDivineTaste.Core.Interfaces;
using TheDivineTaste.Core.Models;

namespace TheDivineTaste.Infrastructure.Services
{
    public class EventService : IEventService
    {
        private readonly IDbConnection _dbConnection;
        private readonly ILogger<EventService> _logger;

        public EventService(IDbConnection dbConnection, ILogger<EventService> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }

        public async Task<IEnumerable<EventItem>> GetEventsAsync()
        {
            var sql = "SELECT * FROM tbl_Events ORDER BY Id ASC";
            return await _dbConnection.QueryAsync<EventItem>(sql);
        }
    }
}
