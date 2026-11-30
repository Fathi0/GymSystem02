using GymSystem.Entites.Enums;

namespace GymSystem.Entites
{
    public class Trainer:GymUser
    {
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
