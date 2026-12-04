namespace Enum_Practice2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeSalary employee1 = EmployeeSalary.Grunt;
            EmployeeSalary employee2 = EmployeeSalary.CEO;
            EmployeeSalary employee3 = EmployeeSalary.Manager;

            DayOfWeek day = DayOfWeek.Wednesday;

            EnumCheck(day);
            EnumCheck(employee1);

            Console.WriteLine(BonusCheck(employee1));
            Console.WriteLine(BonusCheck(employee2));
            Console.WriteLine(BonusCheck(employee3)); ;
        }
        static void EnumCheck (System.Enum e)
        {
            Console.WriteLine("=> Info about {0}", e.GetType().Name);
            Console.WriteLine("Storage type: {0}", Enum.GetUnderlyingType(e.GetType()));

            Array enumData = Enum.GetValues(e.GetType());
            for (int i = 0; i < enumData.Length; i++)
            {
                Console.WriteLine("{0} : {0:D}", enumData.GetValue(i));
            }
            Console.WriteLine();
        }

        static string BonusCheck(EmployeeSalary emp)
        {
            return emp switch
            {
                EmployeeSalary.CEO => "Bonus incoming!",
                EmployeeSalary.Grunt => "No bonus for you!",
                _ => "Invalid employee type"
            };
        }
        enum EmployeeSalary : Int64
        {
            Manager = 100_000,
            Grunt = 10_000,
            CEO = 1_000_000
        }
    }
}