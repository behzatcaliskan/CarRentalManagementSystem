using System;
using System.Collections.Generic;
using System.Text;

namespace RepositUnitWorkApp.Data.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {

        IActivityLogRepository ActivityLog { get; }
        IVehicleRepository Vehicle { get; }
        IVehicleTypeRepository VehicleType { get; }

        IAppUserRepository AppUser { get; }
        IRentalRepository Rental { get; }
        IMessageRepository Message { get; }

        void Save();
    }
}