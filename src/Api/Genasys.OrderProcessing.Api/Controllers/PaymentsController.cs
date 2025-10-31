using Genasys.OrderProcessing.Application.Common.Exceptions;
using Genasys.OrderProcessing.Application.Services;
using Genasys.OrderProcessing.Contracts.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Genasys.OrderProcessing.Api.Controllers
{
    public class PaymentsController : BaseApiController
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("process")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentRequest request)
        {
            var response = await _paymentService.ProcessPaymentAsync(request);
            return Ok(response);
        }

        [HttpGet("{transactionId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPaymentStatus(Guid transactionId)
        {
            var status = await _paymentService.GetPaymentStatusAsync(transactionId);

            if (status == null)
            {
                throw new NotFoundException("PaymentTransaction", transactionId);
            }

            return Ok(status);
        }
    }
}
