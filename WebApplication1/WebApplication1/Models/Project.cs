using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.Common;

namespace WebApplication1.Models
{
    public class Project:Base
    {
        [MinLength(3)]
        [MaxLength(15)]
        public string Title { get; set; }
        [MinLength(3)]
        [MaxLength(15)]
        public string Job { get; set; }
        public string ImgPath { get; set; }
    }
}
