using Microsoft.Identity.Client;

namespace FinalExamWebbApp.Areas.Admin.ViewModels
{
    public class UpdateTeamVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string Profession { get; set; }


    }
}
