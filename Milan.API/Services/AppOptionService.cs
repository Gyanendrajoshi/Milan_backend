using Milan.API.Models;
using Milan.API.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Milan.API.Services
{
    public class AppOptionService : IAppOptionService
    {
        private readonly IAppOptionRepository _repository;

        public AppOptionService(IAppOptionRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<AppOption>> GetByCategoryAsync(string category)
        {
            return await _repository.GetByCategoryAsync(category);
        }

        public async Task<AppOption> AddAsync(string category, string value)
        {
            // Check existence
            if (await _repository.ExistsAsync(category, value))
            {
                throw new System.Exception($"Value '{value}' already exists in {category}");
            }

            var option = new AppOption
            {
                Category = category,
                Value = value,
                IsActive = true
            };

            return await _repository.AddAsync(option);
        }
    }

    public interface IAppOptionService
    {
        Task<IEnumerable<AppOption>> GetByCategoryAsync(string category);
        Task<AppOption> AddAsync(string category, string value);
    }
}
