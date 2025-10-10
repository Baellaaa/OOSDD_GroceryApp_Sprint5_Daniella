using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using Grocery.Core.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grocery.App.ViewModels
{
    [QueryProperty(nameof(Category), nameof(Category))]
    public partial class ProductCategoriesViewModel : BaseViewModel
    {
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductService _productService;
        private string searchText = "";
        public ObservableCollection<ProductCategory> ProductCategories { get; set; } = [];
        public ObservableCollection<Product> AvailableProducts { get; set; } = [];
        public ObservableCollection<Product> Products { get; set; } = [];

        [ObservableProperty]
        Category category;
        public ProductCategoriesViewModel(IProductCategoryService productCategoryService, IProductService productService) 
        {
            _productCategoryService = productCategoryService;
            _productService = productService;
        }
        partial void OnCategoryChanged(Category? oldValue, Category newValue) 
        {
            if (newValue == null) return;

            ProductCategories.Clear();
            List<ProductCategory> productCategoriesList = _productCategoryService.GetAllOnCategoryId(newValue.Id);
            foreach (var item in productCategoriesList)
            {
                ProductCategories.Add(item);
            }
        }
        private void GetAvailableProducts() 
        {
            GetAvailableProducts();
        }
        [RelayCommand]
        public void AddProduct(Product product) 
        {
            AddProduct(product);
        }
        [RelayCommand]
        public void PerformSearch(string searchText) 
        {
            this.searchText = searchText;
            PerformSearch(searchText);
            GetAvailableProducts();
            return;
        }
    }

}
