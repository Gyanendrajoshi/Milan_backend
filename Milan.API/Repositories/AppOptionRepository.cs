using Milan.API.Models;
using Milan.API.Repositories.Base;
using Milan.API.Infrastructure.Database;
using Microsoft.AspNetCore.Http;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Milan.API.Repositories
{
    public interface IAppOptionRepository : IRepository<AppOption>
    {
        Task<IEnumerable<AppOption>> GetByCategoryAsync(string category);
        Task<bool> ExistsAsync(string category, string value);
        new Task<AppOption> AddAsync(AppOption option); // Shadowing generic add if needed, or just use generic CreateAsync logic?
        // Actually BaseRepo has CreateAsync. Let's stick to custom AddAsync for now for simplicity as BaseRepo logic might be distinct.
    }

    public class AppOptionRepository : BaseRepository<AppOption>, IAppOptionRepository
    {
        public AppOptionRepository(
            IDbConnectionFactory connectionFactory,
            IHttpContextAccessor httpContextAccessor)
            : base(connectionFactory, httpContextAccessor, "AppOptions")
        {
        }

        protected override string GetPrimaryKeyColumn() => "Id";

        public async Task<IEnumerable<AppOption>> GetByCategoryAsync(string category)
        {
            const string sql = "SELECT * FROM AppOptions WHERE Category = @Category AND IsActive = 1 AND TenantId = @TenantId ORDER BY Value";
            return await QueryAsync(sql, new { Category = category });
        }

        public async Task<AppOption> AddAsync(AppOption option)
        {
            const string sql = @"
                INSERT INTO AppOptions (TenantId, Category, Value, IsActive, CreatedAt)
                OUTPUT INSERTED.*
                VALUES (@TenantId, @Category, @Value, @IsActive, @CreatedAt)";
            
            var result = await QueryFirstOrDefaultAsync(sql, option);
            if (result == null) throw new System.Exception("Failed to add option");
            return result;
        }

        public async Task<bool> ExistsAsync(string category, string value)
        {
             const string sql = "SELECT COUNT(1) FROM AppOptions WHERE Category = @Category AND Value = @Value AND TenantId = @TenantId";
             return await ExecuteScalarAsync(sql, new { Category = category, Value = value }) > 0;
        }

        public override async Task<int> CreateAsync(AppOption entity)
        {
             const string sql = @"
                INSERT INTO AppOptions (TenantId, Category, Value, IsActive, CreatedAt)
                VALUES (@TenantId, @Category, @Value, @IsActive, @CreatedAt);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            return await ExecuteScalarAsync(sql, entity);
        }

        public override async Task<bool> UpdateAsync(AppOption entity)
        {
            // Not implemented yet
            return true;
        }
    }
}
