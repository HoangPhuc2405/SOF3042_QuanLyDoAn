using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn.Models.ViewModels
{
    public class SearchViewModel
    {
        [Display(Name = "Search")]
        public string? Query { get; set; }

        public List<Item> Items { get; set; } = new();
        public List<Package> Packages { get; set; } = new();
    }
}