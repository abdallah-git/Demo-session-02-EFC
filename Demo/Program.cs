namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {


            using CompanyG01DbContext dbContext = new CompanyG01DbContext();


            #region Add
            //context.ChangeTracker.QueryTrackingBehavior=QueryTrackingBehavior.TrackAll;

            //Employee employee = new Employee()
            //{
            //    //EmpId = 10,
            //    EmpName = "Ahmed Omar",
            //    Age = 25,
            //    EmpolyeeEmail="Ahmed@gmail.com",
            //    Salary = 5000,
            //    Password = "1111",
            //    PhoneNumber = "012020120"
            //};
            //Console.WriteLine("Before Add Local");
            //Console.WriteLine(context.Entry<Employee>(employee).State);

            //// Add Local
            //context.employees.Add(employee);
            //context.Add(employee);
            //context.Set<Employee>().Add(employee);
            //context.Entry<Employee>(employee).State= EntityState.Added;

            //Console.WriteLine("After Add Local");
            //Console.WriteLine(context.Entry<Employee>(employee).State);

            ////add remote
            //context.SaveChanges();

            //Console.WriteLine("After Add Remote");
            //Console.WriteLine(context.Entry<Employee>(employee).State);

            #endregion

            #region Select

            //var Emp = context.employees.Where(E => E.EmpId == 1).FirstOrDefault();
            //context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

            //var Emp = context.employees.AsNoTracking().FirstOrDefault(E => E.EmpId == 1);

            //if (Emp is not null)
            //{
            //    Console.WriteLine(Emp.EmpName);
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);


            //}


            #endregion


            #region Update

            //var Emp = context.employees.FirstOrDefault(E => E.EmpId == 1);

            //if (Emp is not null)
            //{
            //    Console.WriteLine(Emp.EmpName);
            //    Console.WriteLine("Emp before update");
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);

            //    Console.WriteLine("Emp After update");
            //    Emp.EmpName = "Salma Mohamed";
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);


            //    context.SaveChanges();
            //    Console.WriteLine("Emp after  savechanges");
            //    Console.WriteLine(Emp.EmpName);               
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);

            //}


            #endregion

            #region Delete

            //var Emp = context.employees.FirstOrDefault(E => E.EmpId == 3);

            //if (Emp is not null)
            //{
            //    Console.WriteLine(Emp.EmpName);
            //    Console.WriteLine("Emp before delete");
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);

            //    Console.WriteLine("Emp After delete");
            //    Console.WriteLine(Emp.EmpName);
            //    context.Remove(Emp);
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);


            //    context.SaveChanges();
            //    Console.WriteLine("Emp after  savechanges");
            //    Console.WriteLine(Emp.EmpName);
            //    Console.WriteLine(context.Entry<Employee>(Emp).State);

            //}


            #endregion









        }
    }
}
