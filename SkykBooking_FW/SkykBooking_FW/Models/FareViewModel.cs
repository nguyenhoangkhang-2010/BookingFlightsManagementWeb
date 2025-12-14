using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SkykBooking_FW.Models
{
	public class FareViewModel
	{
        public string FareName { get; set; } 
        public decimal Price { get; set; }  
        public string LuggageCarry { get; set; } 
        public string LuggageCheckin { get; set; } 
        public string Flexibility { get; set; }  
        public bool IsRefundable { get; set; } 
        public bool HasMeal { get; set; }     
        public bool HasLounge { get; set; }    
        public string StyleClass { get; set; }
    }
}