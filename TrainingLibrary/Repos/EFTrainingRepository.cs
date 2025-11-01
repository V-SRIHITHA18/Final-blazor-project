using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public class EFTrainingRepository:ITrainingRepository
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();
        public async Task DeleteTrainingAsync(int trainingid)
        {
            Training training2del = await GetTrainingAsync(trainingid);
            try
            {
                ctx.Trainings.Remove(training2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);

            }
        }

        public async Task<List<Training>> GetAllTechnologiesInTrainingAsync(int techid)
        {
            try
            {
                List<Training> tech = await (from c in ctx.Trainings where c.TechnologyId == techid select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No technology found ");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }

        }

        public async Task<List<Training>> GetAllTrainingsAsync()
        {
            List<Training> trainings = await ctx.Trainings.ToListAsync();
            return trainings;
        }

        public async Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerid)
        {
            try
            {
                List<Training> tech = await (from c in ctx.Trainings where c.TrainerId == trainerid select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainers found ");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }

        }

        public async Task<Training> GetTrainingAsync(int trainingid)
        {
            try
            {
                Training training = await (from t in ctx.Trainings where t.TrainingId == trainingid select t).FirstAsync();
                return training;
            }
            catch
            {
                throw new TrainingException("no such training found");
            }
        }

        public async Task NewTrainingAsync(Training training)
        {
            try
            {
                await ctx.Trainings.AddAsync(training);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task UpdateTrainingAsync(int trainingid, Training training)
        {
            Training training2edit = await GetTrainingAsync(trainingid);
            training2edit.StartDate = training.StartDate;
            training2edit.EndDate = training.EndDate;


            try
            {
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
        public async Task InsertTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.Technologies.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
        public async Task InsertTrainerAsync(Trainer trainer)
        {
            try
            {
                await ctx.Trainers.AddAsync(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

    }

}

