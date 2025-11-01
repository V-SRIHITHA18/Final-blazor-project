using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public interface ITrainerRepository
    {
        Task NewTrainerAsync(Trainer trainer);
        Task<Trainer> GetTrainerAsync(int trainerid);
        Task<List<Trainer>> GetAllTrainersAsync();
        Task UpdateTrainerAsync(int trainerid, Trainer trainer);
        Task DeleteTrainerAsync(int trainerid);
        Task<List<Trainer>> GetTrainersByTypeAsync(string type);

    }
}
