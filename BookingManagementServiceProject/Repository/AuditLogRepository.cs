using BookingManagementServiceProject.Data;
using BookingManagementServiceProject.Models;
using BookingManagementServiceProject.Repository.IRepository;

namespace BookingManagementServiceProject.Repository
{
    public class AuditLogRepository : Repository<AuditLog>, IAuditLogRepository
    {
        public AuditLogRepository(BookingDbContext context) : base(context)
        {
        }
    }
}
