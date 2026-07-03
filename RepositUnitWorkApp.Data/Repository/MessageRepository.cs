using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Data.Repository
{
    public class MessageRepository : Repository<Message>, IMessageRepository
    {
        private readonly ApplicationDbContext _context;

        public MessageRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(Message message)
        {
            _context.Messages.Update(message);
        }
    }
}