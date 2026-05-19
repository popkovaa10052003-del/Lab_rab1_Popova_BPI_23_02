using System;

namespace Lab_rab1_Popova_BPI_23_02
{
    public class Worker
    {
        public string LastName { get; set; }
        public decimal Salary { get; set; }
        public DateTime BirthDate { get; set; }

        public int CalculateAge()
        {
            var today = DateTime.Today;
            int age = today.Year - BirthDate.Year;
            if (BirthDate > today.AddYears(-age))
                age--;
            return age;
        }

        public int DaysTo50()
        {
            DateTime fiftyBirthday = BirthDate.AddYears(50);
            if (fiftyBirthday < DateTime.Today)
                return 0;
            return (fiftyBirthday - DateTime.Today).Days;
        }
    }
}