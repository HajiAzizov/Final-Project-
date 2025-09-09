using Final_Project.Data;
using Final_Project.Models;
using Final_Project.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Stripe.BillingPortal;
using Stripe.Checkout;
using Session = Stripe.Checkout.Session;
using SessionCreateOptions = Stripe.Checkout.SessionCreateOptions;
using SessionService = Stripe.Checkout.SessionService;

namespace Final_Project.Controllers
{
    public class PaymentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailSettings _emailSettings;
        private readonly IBasketService _basketService;
        private readonly string _stripeSecretKey;
        public PaymentController(AppDbContext context, UserManager<AppUser> userManager, IOptions<EmailSettings> emailSettings, IBasketService basketService, IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _emailSettings = emailSettings.Value;
            _basketService = basketService;
            _stripeSecretKey = configuration["Stripe:SecretKey"];
        }
        [HttpGet]
        public async Task<IActionResult> CheckOut()
        {
            Stripe.StripeConfiguration.ApiKey = _stripeSecretKey;

            var basketDetails = await _basketService.GetBasketItemsAsync();

            if (basketDetails == null || !basketDetails.Any())
            {
                return RedirectToAction("Index", "Basket");
            }

            var domain = "https://localhost:7142/";

            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + "payment/success",
                CancelUrl = domain + "payment/failed",
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
            };

            foreach (var item in basketDetails)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * 100),
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.ProductName
                        }
                    },
                    Quantity = item.Quantity
                });
            }

            var service = new SessionService();
            Session session = service.Create(options);
            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }



        public async Task<IActionResult> Success(string sessionId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            await _basketService.ClearBasketAsync(user.Id);

            return RedirectToAction("Index", "Home", new { payment = "success" });
        }

    }
}
