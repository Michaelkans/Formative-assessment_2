using System;

namespace CitizenProfile
{
    public class CitizenProfileModel
    {
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }
        public string CitizenshipStatus { get; set; }

        public CitizenProfileModel(string fullName, string idNumber, string citizenship)
        {
            FullName = fullName?.Trim() ?? string.Empty;
            IDNumber = idNumber?.Trim() ?? string.Empty;
            CitizenshipStatus = citizenship ?? string.Empty;
            Age = CalculateAge(IDNumber);
        }

        private int CalculateAge(string idNumber)
        {
            if (string.IsNullOrEmpty(idNumber) || idNumber.Length < 6)
                return -1;

            // First 6 digits = YYMMDD
            string birth = idNumber.Substring(0, 6);
            if (!int.TryParse(birth.Substring(0, 2), out int yy) ||
                !int.TryParse(birth.Substring(2, 2), out int mm) ||
                !int.TryParse(birth.Substring(4, 2), out int dd))
            {
                return -1;
            }

            // Determine century: if YY <= current year % 100 => 2000s else 1900s
            int currentTwoDigitYear = DateTime.Now.Year % 100;
            int year = (yy <= currentTwoDigitYear) ? 2000 + yy : 1900 + yy;

            // Validate month/day
            try
            {
                DateTime birthDate = new DateTime(year, mm, dd);
                int age = DateTime.Now.Year - birthDate.Year;
                if (DateTime.Now < birthDate.AddYears(age)) age--;
                return age;
            }
            catch
            {
                return -1;
            }
        }

        public string ValidateID()
        {
            if (string.IsNullOrEmpty(IDNumber))
                return "ID number is empty.";

            if (IDNumber.Length != 13)
                return "Invalid ID number. Must be 13 digits.";

            if (!long.TryParse(IDNumber, out _))
                return "Invalid ID number. Must contain only digits.";

            if (Age < 0)
                return "Invalid ID number. Birth date could not be parsed.";

            // Example additional check: age must be reasonable
            if (Age > 120 || Age < 0)
                return $"Invalid ID number. Calculated age {Age} is not plausible.";

            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}
