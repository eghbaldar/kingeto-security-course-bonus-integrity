using System.Diagnostics;
using integrity.Models;
using Microsoft.AspNetCore.Mvc;

namespace integrity.Controllers
{
    public class HomeController : Controller
    {
        private readonly ScriptCacheService _scriptCacheService;
        private readonly IWebHostEnvironment _env;
        public HomeController(IWebHostEnvironment env, ScriptCacheService scriptCacheService)
        {
            _env = env;
            _scriptCacheService = scriptCacheService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult LoaderJs()
        {
            string bootLoaderjs = $@"
        (function(){{
            const EXPECTED_HASH = '{_scriptCacheService.IntegrityHash}';
            fetch('/home/GetScript')
                .then(res => {{
                    if (!res.ok) throw new Error('Network error');
                    return res.text();
                }})
                .then(code => {{
                    return crypto.subtle.digest('SHA-256', new TextEncoder().encode(code))
                        .then(hash => {{
                            const base64 = btoa(String.fromCharCode(...new Uint8Array(hash)));
                            const computedHash = `sha256-${{base64}}`;
                            if (computedHash !== EXPECTED_HASH) {{                                
                                alert('Integrity check failed.');
                                return;
                            }}                            
                            const script = document.createElement('script');
                            script.textContent = code;   // fixed typo
                            document.head.appendChild(script);
                        }});
                }})
                .catch(err => console.error('error', err));
        }})();   // added invocation
    ";
            return Content(bootLoaderjs, "application/javascript");
        }
        public IActionResult GetScript()
        {
            var scriptpath = Path.Combine(_env.WebRootPath,"js", "test.js");
            var scriptContent = System.IO.File.ReadAllText(scriptpath);
            return Content(scriptContent, "application/javascript");
        }
    }
}
