// Dosya: Controllers/AdminAnswerController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal.Models.Entities;
using QAPortal.Models.ViewModels.Admin;
using QAPortal.Models.ViewModels.Common;
using QAPortal.Repositories.Abstract;

namespace QAPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminAnswerController : Controller
    {
        private readonly IAnswerRepository _answerRepository;
        private readonly IQuestionRepository _questionRepository;

        public AdminAnswerController(
            IAnswerRepository answerRepository,
            IQuestionRepository questionRepository)
        {
            _answerRepository = answerRepository;
            _questionRepository = questionRepository;
        }

        public async Task<IActionResult> Index()
        {
            var answers = await _answerRepository.GetAllWithDetailsAsync();
            return View(MapToListViewModel(answers));
        }

        [HttpGet]
        public async Task<IActionResult> GetList(string? search, bool? isActive)
        {
            var answers = await _answerRepository.GetAllWithDetailsAsync(search, isActive);
            return Json(AjaxResponseViewModel.Ok("Cevaplar filtrelendi.", MapToListViewModel(answers)));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
                return Json(AjaxResponseViewModel.Fail("Cevap bulunamadı."));

            answer.IsActive = !answer.IsActive;
            answer.UpdatedAt = DateTime.Now;
            _answerRepository.Update(answer);
            await _answerRepository.SaveChangesAsync();

            var msg = answer.IsActive ? "Cevap yayına alındı." : "Cevap gizlendi.";
            return Json(AjaxResponseViewModel.Ok(msg, new { isActive = answer.IsActive }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAccepted(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            if (answer == null)
                return Json(AjaxResponseViewModel.Fail("Cevap bulunamadı."));

            answer.IsAccepted = !answer.IsAccepted;
            answer.UpdatedAt = DateTime.Now;
            _answerRepository.Update(answer);
            await _answerRepository.SaveChangesAsync();

            // Sorunun "Çözüldü" durumunu senkronize et
            var question = await _questionRepository.GetByIdAsync(answer.QuestionId);
            if (question != null)
            {
                var hasAnyAccepted = await _answerRepository.AnyAsync(a => a.QuestionId == question.Id && a.IsAccepted);
                question.IsSolved = hasAnyAccepted;
                question.UpdatedAt = DateTime.Now;
                _questionRepository.Update(question);
                await _questionRepository.SaveChangesAsync();
            }

            var msg = answer.IsAccepted ? "Cevap en iyi çözüm olarak işaretlendi." : "Çözüm işareti kaldırıldı.";
            return Json(AjaxResponseViewModel.Ok(msg, new { isAccepted = answer.IsAccepted }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _answerRepository.AnyAsync(a => a.Id == id);
            if (!exists)
                return Json(AjaxResponseViewModel.Fail("Cevap bulunamadı."));

            await _answerRepository.DeleteWithRelationsAsync(id);
            return Json(AjaxResponseViewModel.Ok("Cevap başarıyla silindi."));
        }

        private static List<AnswerListItemViewModel> MapToListViewModel(List<Answer> answers)
        {
            return answers.Select(a => new AnswerListItemViewModel
            {
                Id = a.Id,
                Content = a.Content,
                QuestionId = a.QuestionId,
                QuestionTitle = a.Question.Title,
                AuthorName = a.User.FullName,
                VoteScore = a.Votes.Sum(v => v.Value),
                IsAccepted = a.IsAccepted,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt
            }).ToList();
        }
    }
}