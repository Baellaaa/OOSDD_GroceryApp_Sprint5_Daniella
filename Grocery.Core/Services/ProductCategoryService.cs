using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grocery.Core.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository _productCategoryRepository;
        
        public ProductCategoryService(IProductCategoryRepository productCategoryRepository) 
        {
            _productCategoryRepository = productCategoryRepository;
        }

        public ProductCategory Add(ProductCategory item)
        {
            return _productCategoryRepository.Add(item);
        }
        public List<ProductCategory> GetAll()
        {
            return _productCategoryRepository.GetAll(); 
        }
        public List<ProductCategory> GetAllOnCategoryId(int id)
        {
            return GetAllOnCategoryId(id);
        }
    }
}
