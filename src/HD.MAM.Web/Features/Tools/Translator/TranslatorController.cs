using HD.Localization;
using HD.MAM.Web.Features.Manager;
using Microsoft.AspNetCore.Mvc;

namespace HD.MAM.Web.Features.Language.Translator
{
    [Area("Tools")]
    public class TranslatorController : MAMController
	{
        public IActionResult Index()
        {
            return View();
        }
    }
}