//T2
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
//T3
employees.AddRange(new List<Employee>() { new Employee()
    {
        Id = 4,
        FirstName = "Ali",
        LastName = "Holikow",
        Age = 22,
        PhoneNumber = "123425673",
        Salary = 4560
    },
    new Employee()
    {
        Id = 5,
        FirstName = "Gury",
        LastName = "Sulayminuv",
        Age = 34,
        PhoneNumber = "349587345",
        Salary = 9000
    },}
    );

//T4
var sorted = employees.OrderBy(e => e.Salary);
foreach (var item in sorted)
{
    System.Console.WriteLine($"{item.Id},{item.FirstName},{item.LastName},{item.Salary}");
}


//T5
employees.RemoveAll(e => e.Age < 25);
foreach (var item in sorted)
{
    System.Console.WriteLine($"{item.Id},{item.FirstName},{item.LastName},{item.Salary},{item.Age}");
}


//T6
var SalaryBig = employees.FindAll(e => e.Salary > 5000);
foreach (var item in SalaryBig)
{
    System.Console.WriteLine($"{item.Id},{item.FirstName},{item.LastName},{item.Salary},{item.Age}");
}


//T7
var FindById = employees.FirstOrDefault(e => e.Id == 3);
if (FindById != null)
{
    employees.Remove(FindById);
}
else
{
    System.Console.WriteLine("Error Employe not found!");
}

//T8
if (!employees.Exists(e => e.FirstName == "Jura"))
{
    employees.Insert(1, new Employee()
    {
        Id = 3,
        FirstName = "Jura",
        LastName = "Inoyatzoda",
        Age = 26,
        PhoneNumber = "987009988",
        Salary = 7800
    });
}


//T9
var newEmployees = new List<Employee>()
{
    new Employee()
    {
        Id = 6,
        FirstName = "Jasur",
        LastName = "Toshmatov",
        Age = 28,
        PhoneNumber = "998877665",
        Salary = 7200
    },
    new Employee()
    {
        Id = 7,
        FirstName = "Dilshod",
        LastName = "Rahimov",
        Age = 32,
        PhoneNumber = "887766554",
        Salary = 6500
    },
    new Employee()
    {
        Id = 8,
        FirstName = "Kamol",
        LastName = "Abdullayev",
        Age = 24,
        PhoneNumber = "776655443",
        Salary = 5800
    }
};

employees.InsertRange(2, newEmployees);


//T10
var sortedDesc = employees.OrderByDescending(e => e.Salary).ToList();



//T1
class Employee
{
    public int Id;
    public string FirstName;
    public string LastName;
    public int Age;
    public string PhoneNumber;
    public decimal Salary;
    public Employee()
    {
        Id = 0;
        FirstName = "";
        LastName = "";
        Age = 0;
        PhoneNumber = "+123456789";
        Salary = 0;
    }
    public Employee(string name, string surname)
    {
        FirstName = name;
        LastName = surname;
    }
    public int GetBirthYear()
    {
        return 2025 - Age;
    }
}


