using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLogicLayer
{
   public class BLLDonaterDetails:USerDetails
    {
        public int DonaterId { set; get; }
        public string DonaterName { set; get; }
        public string DonaterPhNo { set; get; }
        public string DonaterBloodGroup { set; get; }
        public int DonaterAge { set; get; }
        public string DonaterGmail { set; get; }
        public string DonaterDistrictName { set; get; }
        public string DonaterBlockName { set; get; }
        public string DonaterVillageName { set; get; }
    }
}
