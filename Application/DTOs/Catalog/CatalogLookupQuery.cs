using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Catalog
{
    public class CatalogLookupQuery
    {
        public string? Term { get; set; }              // جستجو در Code/Title
        public CatalogType? Type { get; set; }          // فیلتر نوع (bitmask-aware)
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public bool? OnlyActive { get; set; } = true;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;         // picker معمولاً ۲۰ تا کافی است
    }
}
