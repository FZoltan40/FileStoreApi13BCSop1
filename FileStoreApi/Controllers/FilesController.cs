using FileStoreApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FileStoreApi.Controllers
{
    [Route("files")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileStore _fileStore;

        public FilesController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }
    }
}
