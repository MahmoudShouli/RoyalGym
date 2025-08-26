// Domain/Member.cs
using System;

namespace RoyalGym.Domain
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public byte[] FingerprintTemplate { get; set; } = Array.Empty<byte>();

        public bool IsActive => DateTime.Today <= EndDate;
    }
}