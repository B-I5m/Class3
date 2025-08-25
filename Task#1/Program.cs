var employees = new List<Employee>()
{
    new Employee()
    {
        Id = 1,
        FirstName = "Alijon",
        LastName = "Zabirov",
        Age = 24,
        PhoneNumber = "881667007",
        Salary = 4000
    },
    new Employee()
    {
        Id = 2,
        FirstName = "Nurullo",
        LastName = "Sulaymonov",
        Age = 30,
        PhoneNumber = "908765432",
        Salary = 8000
    },
    new Employee()
    {
        Id = 3,
        FirstName = "Shodmon",
        LastName = "Inoyatzoda",
        Age = 26,
        PhoneNumber = "987009988",
        Salary = 7800
    },

};

employees.AddRange(new List<Employee>()
{
    new Employee() { Id = 3, FirstName = "Shodmon", LastName = "Inoyatzoda", Age = 26, PhoneNumber = "987009988", Salary = 7000 },
    new Employee() { Id = 4, FirstName = "Daler", LastName = "Rahmonov", Age = 32, PhoneNumber = "909876543", Salary = 7200 }
});

    //section2
        // Employee emp1 = new Employee("Alex", "Smith");
        // emp1.Age = 25;
        // emp1.Salary = 1200m;

        // Console.WriteLine($"{emp1.FirstName} {emp1.LastName}, {emp1.Age} years old");
        // Console.WriteLine("Birth Year: " + emp1.GetBirthYear());

//section4
// foreach (var emp in employees.OrderByDescending(e => e.Salary))
// {
//     Console.WriteLine($"{emp.Id}. {emp.FirstName} {emp.LastName} - Salary: {emp.Salary}");
// }

//section5
// employees.RemoveAll(e => e.Age < 25);
//     foreach (var emp in employees)
//     {
//         Console.WriteLine($"{emp.Id}. {emp.FirstName} {emp.LastName} - Salary: {emp.Salary}");
//     }

//section6
// var k = employees.FindAll(e => e.Salary > 5000);
// foreach (var emp in k)
// {
//     Console.WriteLine($"{emp.Id}. {emp.FirstName} {emp.LastName} - Salary: {emp.Salary}");
// }

//section7
// employees.FirstOrDefault(e => e.Id == 3);
// foreach (var emp in employees)
// {
//     Console.WriteLine($"{emp.Id}. {emp.FirstName} {emp.LastName} - Salary: {emp.Salary}");
// }