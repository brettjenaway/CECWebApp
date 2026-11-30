using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CECWebApp.Domain.Entities
{
    public class PaginationMetadata
    {
        // total number of items in the database
        public int TotalItemCount { get; set; }

        // total number of pages
        public int TotalPageCount { get; set; }

        // number of items per page
        public int ItemsPerPage { get; set; }

        // current page
        public int CurrentPage { get; set; }

        public PaginationMetadata(int totalItemCount, int pageSize, int currentPage)
        {
            TotalItemCount = totalItemCount;
            ItemsPerPage = pageSize;
            CurrentPage = currentPage;
            TotalPageCount = (int)Math.Ceiling(totalItemCount / (double)pageSize);
        }
    }
}
