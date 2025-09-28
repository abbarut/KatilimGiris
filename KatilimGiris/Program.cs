namespace KatilimGiris
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var employee = new Employee();

            employee.FirstName = "Ahmet";
            employee.LastName = "Can";
            employee.Age = 26;
            employee.JopTittle = "Enginer";
            employee.Salary = 150000;
            employee.PhoneNumber = "5306655251";


            Console.WriteLine($"Hi. My Phone Number: {employee.PhoneNumber}");
            Console.WriteLine($"Hi. My Salary: {employee.Salary} Amerikan Dolar");











            /*
            var student = new Student();

            student.FirstName = "Alaattin";
            student.LastName = "Barut";
            student.Age = 22;
            student.Lessons = "Math";
            student.PhoneNumber = "05302657780";

            Console.WriteLine("Telefon numaram " +  student.PhoneNumber);
            */


        }
    }
}
