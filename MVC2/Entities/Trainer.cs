using GymManagementSystem.Entities.Enums;
using GymManagementSystem.Entity;

namespace GymManagementSystem.Entities
{
    public class Trainer : GymUser
    {
       
      
        public Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
