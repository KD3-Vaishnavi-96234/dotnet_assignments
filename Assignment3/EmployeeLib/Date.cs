using System;

namespace EmployeeLib
{
    public class Date
    {
        private int _day;
        private int _month;
        private int _year;

        public int Day
        {
            get => _day;
            set => _day = value;
        }

        public int Month
        {
            get => _month;
            set => _month = value;
        }

        public int Year
        {
            get => _year;
            set => _year = value;
        }

        public Date()
        {
            _day = 1;
            _month = 1;
            _year = 2000;
        }

        public Date(int day, int month, int year)
        {
            _day = day;
            _month = month;
            _year = year;
        }

        public void AcceptDate()
        {
            Console.Write("Enter Day: ");
            _day = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Month: ");
            _month = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Year: ");
            _year = Convert.ToInt32(Console.ReadLine());
        }

        public void PrintDate()
        {
            Console.WriteLine(ToString());
        }

        public bool IsValid()
        {
            try
            {
                DateTime dt = new DateTime(_year, _month, _day);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public override string ToString()
        {
            return $"{_day:D2}/{_month:D2}/{_year}";
        }

        public static int CalculateAge(Date dob)
        {
            if (!dob.IsValid()) return 0;

            DateTime today = DateTime.Today;
            int age = today.Year - dob.Year;

            if (today.Month < dob.Month || (today.Month == dob.Month && today.Day < dob.Day))
            {
                age--;
            }
            return age;
        }
    }
}
