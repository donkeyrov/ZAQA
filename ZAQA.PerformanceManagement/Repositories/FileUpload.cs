using Microsoft.AspNetCore.Hosting;

namespace ZAQA.PerformanceManagement.Repositories
{
    public class FileUpload
    {
        private readonly IWebHostEnvironment _environment;
        public FileUpload(IWebHostEnvironment env)
        {
            _environment = env;
        }

        public string GetWebRootPath()
        {
            return _environment.ContentRootPath;
        }
    }
}
