using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels
{
    public class EditPlanViewModel
    {

        [Display( Name= "Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; }
        [Required(ErrorMessage = "DurationInDays is required")]
        [Range(1, 365, ErrorMessage = "DurationInDays must be between 1 and 365")]
        [Display(Name = "Duration (Days)")]
        public int DurationInDays { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 100000 , ErrorMessage = "Price must be a positive number")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }
        public object DurationDays { get; internal set; }
    }
}
