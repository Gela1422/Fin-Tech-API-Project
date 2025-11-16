
using FinTechAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinTechAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private static List<Transaction> _transactions = new List<Transaction>();
        // ENDPOINT 1: GET /api/account/transactions
        [HttpGet("transactions")]
        public IActionResult GetTransactions()
        {
            return Ok(_transactions);
        }

        // ENDPOINT 2: POST /api/account/transactions
        [HttpPost("transactions")]
        public IActionResult AddTransaction([FromBody] Transaction newTransaction)
        {
            newTransaction.Id = Guid.NewGuid();
            newTransaction.Timestamp = DateTime.UtcNow;

            _transactions.Add(newTransaction);

            return CreatedAtAction(nameof(GetTransactions), newTransaction);
        }

        // ENDPOINT 3: GET /api/account/balance
        [HttpGet("balance")]
        public IActionResult GetBalance()
        {
            decimal currentBalance = _transactions.Sum(t => t.Amount);
            var response = new
            {
                Balance = currentBalance,
                AsOf = DateTime.UtcNow
            };
            return Ok(response);
        }
    }
}
