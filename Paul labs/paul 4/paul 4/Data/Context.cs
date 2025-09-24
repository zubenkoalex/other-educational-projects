using paul_4.Models;
using static System.Reflection.Metadata.BlobBuilder;

namespace paul_4.Data
{
    public class Context
    {
        private static List<User> users = new()
        {
            new User()
            {
                ID = 1,
                FIO = "Ivan",
                NumberPhone = "qwe@mail.ru",
            },
            new User()
            {
                ID = 2,
                FIO = "Lua",
                NumberPhone = "zxc@mail.ru",   
            },
            new User()
            {
                ID = 3,
                FIO = "qwe123",
                NumberPhone = "asd@mail.ru",
            }
        };
        private static List<Bid> bids = new()
        {
            new Bid()
            {
                ID = 123,
                DateAdd = DateOnly.FromDateTime(DateTime.Now),
                TypeAuto = TypeAuto.jeep,
                ModelAuto = "12ss",
                Description = "страшно и не понятно",
                Status = Status.available,

                Client = users[0]
            },
            new Bid()
            {
                ID = 124,
                DateAdd = DateOnly.FromDateTime(DateTime.Now),
                TypeAuto = TypeAuto.hetchback,
                ModelAuto = "12ss",
                Description = "страшно и не понятно",
                Status = Status.issued,
                Client = users[1]
            }
        };
        public List<User> Users { get { return users; } set { users = value; } }

        public List<Bid> Bids { get { return bids; } set { bids = value; } }
    }
}
