using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Areas.Admin.ModelViews.ProjectVM
{
    public class AddProjectVM
    {
        [MinLength(3)]
        [MaxLength(15)]
        public string Title { get; set; }
        [MinLength(3)]
        [MaxLength(15)]
        public string Job { get; set; }
        public IFormFile Photo { get; set; }
    }
}
