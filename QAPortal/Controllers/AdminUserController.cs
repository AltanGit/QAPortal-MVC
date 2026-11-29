// Dosya: Controllers/AdminUserController.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public AdminUserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllWithStatsAsync();
            return View(MapToListViewModel(users));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? search)
        {
            var users = await _userRepository.GetAllWithStatsAsync(search);
            return Json(AjaxResponseViewModel.Ok("Kullanıcılar listelendi.", MapToListViewModel(users)));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
            if (id == currentUserId)
                return Json(AjaxResponseViewModel.Fail("Kendi aktif yönetici hesabınızı pasife alamazsınız."));

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return Json(AjaxResponseViewModel.Fail("Kullanıcı bulunamadı."));

            user.IsActive = !user.IsActive;
            user.UpdatedAt = DateTime.Now;
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            var msg = user.IsActive ? "Kullanıcı hesabı aktifleştirildi." : "Kullanıcı hesabı pasife alındı.";
            return Json(AjaxResponseViewModel.Ok(msg, new { isActive = user.IsActive }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(int id, string role)
        {
            if (role != "Admin" && role != "User")
                return Json(AjaxResponseViewModel.Fail("Geçersiz rol seçimi."));

            var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : 0;
            if (id == currentUserId && role != "Admin")
                return Json(AjaxResponseViewModel.Fail("Kendi yönetici rolünüzü düşüremezsiniz."));

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return Json(AjaxResponseViewModel.Fail("Kullanıcı bulunamadı."));

            user.Role = role;
            user.UpdatedAt = DateTime.Now;
            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            return Json(AjaxResponseViewModel.Ok($"{user.FullName} kullanıcısının rolü '{role}' olarak güncellendi.", new { role = user.Role }));
        }

        private static List<UserListItemViewModel> MapToListViewModel(List<AppUser> users)
        {
            return users.Select(u => new UserListItemViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                ReputationScore = u.ReputationScore,
                QuestionCount = u.Questions.Count,
                AnswerCount = u.Answers.Count,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            }).ToList();
        }
    }
}