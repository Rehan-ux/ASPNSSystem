using BLayer.Repositories;

using DLayer.Entities;
using System;

namespace BLayer.Infrastructure
{
    public interface IUnitOfWork : IDisposable
    {

        GenderRepository GenderRepository { get; }

        //
        CustomerRepository CustomerRepository { get; }
        EmployeeRepository EmployeeRepository { get; }
        DepartmentRepository DepartmentRepository { get; }

        int Save();

      
        
    }
}
