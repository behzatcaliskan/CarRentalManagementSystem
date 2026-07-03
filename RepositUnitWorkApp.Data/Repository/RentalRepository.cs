using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RepositUnitWorkApp.Data.Repository.IRepository;
using RepositUnitWorkApp.Model;

namespace RepositUnitWorkApp.Data.Repository
{
    public class RentalRepository : Repository<Rental>, IRentalRepository
    {
        private readonly ApplicationDbContext _context;

        public RentalRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
    }
}