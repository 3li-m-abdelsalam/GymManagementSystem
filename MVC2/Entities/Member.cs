using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entity
{
    public class Member : GymUser
    {
     
        public string?  Photo { get; set; }
        public ICollection<Membership> Plans { get; set; }
    }
}
