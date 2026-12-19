using AutoMapper.Execution;
using Gym_mvc_.Entities;
using System.Linq.Expressions;

namespace Gym_mvc_.Repositoires.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Members>
    {

      

        Task<Members?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime Now , CancellationToken ct = default);

      
    }


}
