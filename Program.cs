using static assignment.EmployeeSalaryAggregation;

namespace assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Q1. Detect Duplicate Characters in a String*/
            string mystring = "Programming";
            var result = FindDuplicateCharactersinString.FindDuplicateCharacters(mystring);
            Console.WriteLine($"[{string.Join(", ", result)}]");


            /*Q2. Employee Salary Aggregation*/

            var logs = new List<WorkLog>
        {
            new WorkLog { EmployeeName = "Alice", HoursWorked = 8, HourlyRate = 100 },
            new WorkLog { EmployeeName = "Bob", HoursWorked = 6, HourlyRate = 150 },
            new WorkLog { EmployeeName = "Alice", HoursWorked = 4, HourlyRate = 100 }
        };

            var result1 = CalculateTotalSalaries(logs);

            foreach (var kvp in result1)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }


            /*Q3. Find First Non-Repeating Character*/
            Console.WriteLine(FirstNonRepeatingCharacter.FirstUniqueCharacter("swiss"));
            Console.WriteLine(FirstNonRepeatingCharacter.FirstUniqueCharacter("aabb"));

            /*Q4. Buggy Code Debugging – Fix the LINQ Query*/
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
            var result2 = numbers.Where(n => n % 2 == 0).Select(n => n * 2).ToList();
            Console.WriteLine(String.Join(", ", result2));

            //Bug: Condition n % 2 == 1 selects odd numbers, but we need even numbers.
            //Changed condition to n % 2 == 0.


        }
    }
}
