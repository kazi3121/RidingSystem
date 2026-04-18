namespace RideSharing.Users
{
    public abstract class User
    {
        public int Id { get; }
        public string Name { get; }
        public string Phone { get; }

        protected User(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }

        public abstract void DisplayInfo();
        public abstract string GetRole();
    }
}
