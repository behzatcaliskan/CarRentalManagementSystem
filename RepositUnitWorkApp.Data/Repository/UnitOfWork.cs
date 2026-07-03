using RepositUnitWorkApp.Data.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace RepositUnitWorkApp.Data.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActivityLogRepository ActivityLog => new ActivityLogRepository(_context);
        public IVehicleRepository Vehicle => new VehicleRepository(_context);

        public IVehicleTypeRepository VehicleType => new VehicleTypeRepository(_context);

        public IAppUserRepository AppUser => new AppUserRepository(_context);

        public IRentalRepository Rental => new RentalRepository(_context);

        public IMessageRepository Message => new MessageRepository(_context);

        public void Dispose()
        {
            _context.Dispose();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
