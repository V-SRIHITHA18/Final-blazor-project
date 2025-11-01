using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITrainingRepository
    {
        Task NewTrainingAsync(Training training);
        Task<Training> GetTrainingAsync(int trainingid);
        Task<List<Training>> GetAllTrainingsAsync();
        Task UpdateTrainingAsync(int trainingid, Training training);
        Task DeleteTrainingAsync(int trainingid);
        Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerid);
        Task<List<Training>> GetAllTechnologiesInTrainingAsync(int techid);
        Task InsertTechnologyAsync(Technology technology);
        Task InsertTrainerAsync(Trainer trainer);

    }
}
