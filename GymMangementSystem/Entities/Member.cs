using GymMangementSystem.Enums;
using System.Net;

namespace GymMangementSystem.Entities
{
    public class Member :GymUser
    {

        //  CreatedAt---->JoinDate

        public string? Photo { get; set; }
        public ICollection<MemberShip> Plans { get; set; } = new List<MemberShip>();
    }
}
