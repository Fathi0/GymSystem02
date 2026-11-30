using GymSystem.Entites.Enums;

namespace GymSystem.Entites
{
    public class Member:GymUser
    {
        public string? Photo { get; set; }
        public ICollection<MemberShip> Plans { get; set; }
    }
}
