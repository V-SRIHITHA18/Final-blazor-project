using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public class EFTraineeRepository:ITraineeRepository
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();
        public async Task DeleteTraineeAsync(int tid, int eid)
        {
            Trainee trainee2del = await GetTraineeAsync(tid, eid);
            try
            {
                ctx.Trainees.Remove(trainee2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);

            }

        }

        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            List<Trainee> trainees = await ctx.Trainees.ToListAsync();
            return trainees;

        }

        public async Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int eid)
        {
            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.EmpId == eid select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Employee found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Trainee>> GetAllTrainingsByTraineeAsync(int trainingid)
        {
            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.TrainingId == trainingid select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainings found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<Trainee> GetTraineeAsync(int tid, int eid)
        {
            try
            {
                Trainee trainee = await (from tr in ctx.Trainees where tr.TrainingId == tid select tr).FirstAsync();
                return trainee;
            }
            catch
            {
                throw new TrainingException("no such trainee found");
            }

        }

        public async Task<List<Trainee>> GetTraineesByStatusAsync(string status)
        {
            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.Status == status select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No such status found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }

        }

        public async Task NewTraineeAsync(Trainee trainee)
        {
            try
            {
                await ctx.Trainees.AddAsync(trainee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }


        }
        public async Task UpdateTraineeAsync(int tid, int eid, Trainee trainee)
        {
            Trainee trainee2edit = await GetTraineeAsync(tid, eid);

            trainee2edit.Status = trainee.Status;

            try
            {
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }

        }
        public async Task InsertEmployeeAsync(Employee employee)
        {
            try
            {
                ctx.Employees.AddAsync(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

    }

}

