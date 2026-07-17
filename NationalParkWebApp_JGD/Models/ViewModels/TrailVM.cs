using Microsoft.AspNetCore.Mvc.Rendering;

namespace NationalParkWebApp_JGD.Models.ViewModels
{
    public class TrailVM
    {
       
            public IEnumerable<SelectListItem> NationalParkList { get; set; }
            public Trail Trail { get; set; }
        
    }
}
