using PrintNest.Domain.Enums;
using PrintNest.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PrintNest.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public int Age { get; private set; }
        public Email? Email { get; private set; } = null;
        public string PhoneNumber { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRole UserRole { get; private set; }
        public bool IsPhoneVerified { get; private set; }
        public bool IsEmailVerified { get; private set; }
        public bool IsActie {  get; private set; }

        private User() { }

        private User(string fullName,
            int age,
            Email email,
            string phoneNumber,
            string passwordHash,
            UserRole userRole
            )
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Age = age;
            Email = email;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            UserRole = userRole;
            IsPhoneVerified = false;
            IsEmailVerified = false;
            IsActie = true;
        }
        public static User CreateCustomer(string fullName,
            int age,
            Email email,
            string phoneNumber,string passwordHash)
        {
            return new User(fullName, age, email, phoneNumber, passwordHash,  UserRole.Customer);
        }
        public static User CreateAdmin(string fullName,
            int age,
            Email email,
            string phoneNumber, string passwordHash)
        {
            return new User(fullName, age, email, phoneNumber, passwordHash, UserRole.Admine);
        }
    }
}
