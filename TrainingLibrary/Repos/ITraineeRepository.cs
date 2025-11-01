using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITraineeRepository
    {
        Task NewTraineeAsync(Trainee trainee);
        Task<Trainee> GetTraineeAsync(int tid, int eid);
        Task<List<Trainee>> GetAllTraineesAsync();
        Task UpdateTraineeAsync(int tid, int eid, Trainee trainee);
        Task DeleteTraineeAsync(int tid, int eid);
        Task<List<Trainee>> GetTraineesByStatusAsync(string status);
        Task<List<Trainee>> GetAllTrainingsByTraineeAsync(int trainingid);
        Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int eid);
        Task InsertEmployeeAsync(Employee employee);
    }
}
