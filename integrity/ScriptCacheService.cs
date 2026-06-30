using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace integrity
{
    public class ScriptCacheService
    {
        public string ScriptContent { get;}
        public string IntegrityHash { get;}
        public ScriptCacheService(IWebHostEnvironment env)
        {
            ///////////////////
            /// تبدیل کدهای داخل جاواسکریپ به هش
            ///////////////////
            
            // 1: خواندن فایل یک بار موقع اجرای برنامه
            var scriptPath =
                Path.Combine(env.WebRootPath, "js", "test.js");
            ScriptContent = System.IO.File.ReadAllText(scriptPath);

            // 2. محاسبه ی هش یک بار
            var bytes = Encoding.UTF8.GetBytes(ScriptContent);
            var hashbytes =SHA256.HashData(bytes);
            var base64hash = Convert.ToBase64String(hashbytes);
            IntegrityHash = $"sha256-{base64hash}";

        }
    }
}
