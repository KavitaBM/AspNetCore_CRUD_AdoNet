using Microsoft.AspNetCore.Mvc;
using AspNetCore_CRUD_AdoNet.Models;

namespace AspNetCore_CRUD_AdoNet.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddEmployee(EmpModel emp)
        {
            if(ModelState.IsValid)
            {
                EmpRepository obj = new EmpRepository();
                obj.AddEmployee(emp);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
        public IActionResult GetAllEmpDetails()
        {
            EmpRepository obj=new EmpRepository();
            ModelState.Clear();
            return View(obj.GetAllEmployees());
        }

        public IActionResult EditEmp(int id)
        {
            EmpRepository obj = new EmpRepository();
            return View(obj.GetAllEmployees().Find(emp=>emp.Id==id));
        }
        [HttpPost]
        public IActionResult EditEmp(EmpModel emp)
        {
            if(ModelState.IsValid)
            {
                EmpRepository obj= new EmpRepository();
                obj.UpdateEmployee(emp);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
        public IActionResult DeleteEmp(int id)
        {
            if(ModelState.IsValid)
            {
                EmpRepository obj=new EmpRepository();
                obj.DeleteEmployee(id);
                return RedirectToAction("GetAllEmpDetails");
            }
            return View();
        }
    }
}
