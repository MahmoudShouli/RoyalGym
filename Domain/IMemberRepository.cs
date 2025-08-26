// Domain/IMemberRepository.cs
using System.Collections.Generic;

namespace RoyalGym.Domain
{
    public interface IMemberRepository
    {
        void EnsureCreated();
        IEnumerable<Member> GetAll();
        IEnumerable<Member> SearchByName(string query);
        int Insert(Member member);
        void Update(Member member);
    }
}