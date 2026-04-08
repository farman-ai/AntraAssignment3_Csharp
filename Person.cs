using System;
using System.Collections.Generic;

namespace ModularApp
{
    // Abstraction: Abstract base class providing common behavior
    public abstract class Person : IPersonService
    {
        // Encapsulation: Private fields with controlled access
        private DateTime _dob;
        private decimal _baseSalary;
        private List<string> _addresses = new List<string>();

        public string Name { get; set; }

        public decimal BaseSalary 
        { 
            get { return _baseSalary; }
            set { if (value >= 0) _baseSalary = value; }
        }

        public Person(string name, DateTime dob)
        {
            Name = name;
            _dob = dob;
        }

        public int CalculateAge()
        {
            return DateTime.Now.Year - _dob.Year;
        }

        public List<string> GetAddresses()
        {
            return _addresses;
        }

        public void AddAddress(string address)
        {
            _addresses.Add(address);
        }

        // Polymorphism: Virtual method meant to be overridden
        public virtual decimal CalculateSalary()
        {
            return BaseSalary;
        }
    }
}