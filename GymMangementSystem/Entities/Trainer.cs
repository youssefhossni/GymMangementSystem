using GymMangementSystem.Enums;

namespace GymMangementSystem.Entities
{
    public class Trainer :GymUser
    {
     

     //CreatedAt--->HireDate by using fluent apis

        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
