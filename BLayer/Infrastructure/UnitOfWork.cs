using BLayer.Helpers;
using BLayer.Repositories;

using DLayer.DBContext;
using DLayer.Entities;

namespace BLayer.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDBContext _ctx;
        public UnitOfWork(AppDBContext ctx)
        {
            _ctx = ctx;
            _ctx.ChangeTracker.LazyLoadingEnabled = true;
        }
            public GenderRepository GenderRepository =>  new GenderRepository(_ctx);
        /// <summary>
        /// /
        /// </summary>
        public CustomerRepository CustomerRepository => new CustomerRepository(_ctx);
        public EmployeeRepository EmployeeRepository => new EmployeeRepository(_ctx);
        public DepartmentRepository DepartmentRepository => new DepartmentRepository(_ctx);



        public void Dispose()
        {
            _ctx.Dispose();
        }



        public int Save()
        {



            return _ctx.SaveChanges();
        }
    }
}
