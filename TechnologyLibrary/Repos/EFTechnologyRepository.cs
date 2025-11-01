using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public class EFTechnologyRepository:ITechnologyRepository
    {
        ZelisTechnologyDBContext ctx = new ZelisTechnologyDBContext();
        public async Task DeleteTechnologyAsync(int techid)
        {
            Technology tech2del = await GetTechnologyAsync(techid);
            try
            {
                ctx.Technologies.Remove(tech2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);

            }
        }

        public async Task<List<Technology>> GetAllTechnologiesAsync()
        {
            List<Technology> technologies = await ctx.Technologies.ToListAsync();
            return technologies;
        }

        public async Task<List<Technology>> GetTechnologiesByLevelAsync(string level)
        {
            try
            {
                List<Technology> technologies = await (from t in ctx.Technologies where t.TechLevel == level select t).ToListAsync();
                return technologies;
            }
            catch
            {
                throw new TechnologyException("no such technology level found");
            }
        }

        public async Task<Technology> GetTechnologyAsync(int techid)
        {
            try
            {
                Technology technology = await (from t in ctx.Technologies where t.TechnologyId == techid select t).FirstAsync();
                return technology;
            }
            catch
            {
                throw new TechnologyException("no such technology found");
            }
        }

        public async Task NewTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.Technologies.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task UpdateTechnologyAsync(int techid, Technology technology)
        {
            Technology tech2edit = await GetTechnologyAsync(techid);
            tech2edit.TechName = technology.TechName;
            tech2edit.TechLevel = technology.TechLevel;
            tech2edit.Duration = technology.Duration;

            try
            {
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }
    }

}

