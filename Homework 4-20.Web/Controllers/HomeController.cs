using Homework_4_20.Data;
using Homework_4_20.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Homework_4_20.Web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=SimpleAdsAuth;Integrated Security=true;Trust Server Certificate=true;";

        public IActionResult Index()
        {
            var repo = new SimpleAdRepository(_connectionString);
            List<SimpleAd> ads = repo.GetAllAds();
            int? currentUserId = GetCurrentUserId();
            var vm = new HomeViewModel
            {
                Ads = ads.Select(ad => new AdViewModel
                {
                    Ad = ad,
                    CanDelete = currentUserId != null && ad.UserId == currentUserId
                }).ToList()
            };

            return View(vm);
        }

        [Authorize]
        public IActionResult NewAd()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public IActionResult NewAd(SimpleAd ad)
        {
            var adRepo = new SimpleAdRepository(_connectionString);

            int? currentUserId = GetCurrentUserId();
            ad.UserId = currentUserId.Value;

            adRepo.AddSimpleAd(ad);

            return Redirect("/");
        }

        [Authorize]
        public IActionResult MyAccount()
        {
            var adRepo = new SimpleAdRepository(_connectionString);
            var currentUserId = GetCurrentUserId().Value;            

            return View(new MyAccountViewModel
            {
                Ads = adRepo.GetAdsForUser(currentUserId)
            });
        }

        [Authorize]
        [HttpPost]
        public IActionResult DeleteAd(int adId)
        {
            var adRepo = new SimpleAdRepository(_connectionString);

            var userIdForAd = adRepo.GetUserIdForAd(adId);
            var currentUserId = GetCurrentUserId().Value;

            if (currentUserId == userIdForAd)
            {
                adRepo.DeleteAd(adId);
            }

            return Redirect("/");
        }

        private int? GetCurrentUserId()
        {
            var repo = new UserRepository(_connectionString);
            if (!User.Identity.IsAuthenticated)
            {
                return null;
            }
            var user = repo.GetByEmail(User.Identity.Name);
            if(user == null)
            {
                return null;
            }

            return user.Id;
        }
    }
}
