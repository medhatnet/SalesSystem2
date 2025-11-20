using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace SalesSystem.Application.Features.Inventory.DTOs
    {
        public class ItemDto
        {
            public int ItemId { get; set; }
            public string Barcode { get; set; }
            public string Name { get; set; }
            public string UnitName { get; set; }
        }
    }

