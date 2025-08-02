using Employee_API_TASK.DBContext;
using Employee_API_TASK.Model;
using Microsoft.AspNetCore.Mvc;

namespace Employee_API_TASK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
                                                                                                                                                                                 {
        private readonly EmployeeDbContext _db;

        public EmployeeController(EmployeeDbContext db)
        {
            _db = db;
        }


        [HttpPost]
        [Route("Create")]
        public IActionResult Create(Employee emp)
        {
            try
            {
                _db.Emptable.Add(emp);
                _db.SaveChanges();
                return Ok("Data Successfully Added");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                var list = _db.Emptable.ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpGet]
        [Route("GetById")]
        public IActionResult GetId(int id)
        {
            var empid = _db.Emptable.Find(id);
            if(empid != null)
            {
                return Ok(empid);
            }
            return BadRequest("The Employee is Not Found");

        }
        [HttpPut]
        [Route("Update/{id}")]
        public IActionResult Update(int id,Employee emp)
        {
            var up=_db.Emptable.Find(id);
            if (up != null)
            {
                up.Name = emp.Name;
                up.Position = emp.Position;
                up.Department = emp.Department;
                _db.SaveChanges();
                return Ok("Employee Details Updated Successfully");
            }
            return BadRequest("Employee Details Not Updated");

        }
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(int id)
        {
            var empid= _db.Emptable.Find(id);
            if(empid != null)
            {
                _db.Emptable.Remove(empid);
                _db.SaveChanges();
                return Ok("Delete Successfully");
            }
            return BadRequest("The empid is not Found ");
        }
    }
}
