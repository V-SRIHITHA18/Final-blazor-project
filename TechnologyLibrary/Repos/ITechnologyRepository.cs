using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;
namespace TechnologyLibrary.Repos
{
    public interface ITechnologyRepository
    {
        Task NewTechnologyAsync(Technology technology);
        Task<Technology> GetTechnologyAsync(int techid);
        Task<List<Technology>> GetAllTechnologiesAsync();
        Task UpdateTechnologyAsync(int techid, Technology technology);
        Task DeleteTechnologyAsync(int techid);
        Task<List<Technology>> GetTechnologiesByLevelAsync(string level);

    }
}
