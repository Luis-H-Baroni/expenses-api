using ExpensesApi.Infrastructure;
using ExpensesApi.Modules.Transactions.Dtos;
using ExpensesApi.Modules.Transactions.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExpensesApi.Modules.Transactions.Controllers
{

    [ApiController]
    [Route("transactions")]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TransactionController(AppDbContext db)
        {// primary constructor?
            _db = db;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok("Hi");
        }

        [HttpPost]
        public IActionResult CreateTransaction([FromBody] CreateTransactionDto request)
        {
            Transaction transaction = new(1, request.Type, request.Name, request.Amount, new DateTime());
            _db.Transactions.Add(transaction);
            _db.SaveChanges();
            

            return Ok(_db.Transactions.ToList());
        }
    }
}

