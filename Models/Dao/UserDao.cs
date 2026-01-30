using Models.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Dao
{
    public class UserDao
    {
        private OnlineShopDbContext _context;

        public UserDao()
        {
            _context = new OnlineShopDbContext();
        }
        public long Insert(User entity)
        {
            _context.Users.Add(entity);
            _context.SaveChanges();
            return entity.ID;
        }

        public User GetByName(string userName)
        {
            return _context.Users.SingleOrDefault(x => x.UserName == userName);
        }

        public bool Login(string userName, string password)
        {
            var result = _context.Users.Count(x => x.UserName == userName && x.Password == password);
            if (result > 0)
                return true;
            else
                return false;
        }
    }
}
