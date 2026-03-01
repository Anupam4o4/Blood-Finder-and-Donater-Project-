using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Dataacceslayer;
using System.Data.SqlClient;
using System.Data;
namespace BusinessLogicLayer
{
    public class BLL:BLLDonaterDetails
    {
        public int InsertNewDonater()
        {
            DAL dal = new DAL();
            dal.DonaterName = this.DonaterName;
            dal.DonaterPhNo = this.DonaterPhNo;
            dal.DonaterBloodGroup = this.DonaterBloodGroup;
            dal.DonaterAge = this.DonaterAge;
            dal.DonaterGmail = this.DonaterGmail;
            dal.DonaterDistrictName = this.DonaterDistrictName;
            dal.DonaterBlockName = this.DonaterBlockName;
            dal.DonaterVillageName = this.DonaterVillageName;
            int rowseffected = dal.AddNewDonater();
            return rowseffected;
        }
        public List<DALDonaterDetails> getDonaterInfoForUpdate(){
            DAL dal = new DAL();
            dal.DonaterPhNo = this.DonaterPhNo;
            List<DALDonaterDetails> info = dal.GetDonaterDetailsForUpdate();
            return info;
        }
        public int UpdateInfo()
        {
            DAL dal = new DAL();
            dal.DonaterId = this.DonaterId;
            dal.DonaterName = this.DonaterName;
            dal.DonaterPhNo = this.DonaterPhNo;
            dal.DonaterBloodGroup = this.DonaterBloodGroup;
            dal.DonaterAge = this.DonaterAge;
            dal.DonaterGmail = this.DonaterGmail;
            dal.DonaterDistrictName = this.DonaterDistrictName;
            dal.DonaterBlockName = this.DonaterBlockName;
            dal.DonaterVillageName = this.DonaterVillageName;
            int rows = dal.UpdateDonaterDetails();
            return rows;
        }
        public List<DALDonaterDetails> getDistrictName()
        {
            DAL dal = new DAL();
            List<DALDonaterDetails> details =dal.GetDistrictName();
            return details;
        }
        public List<DALDonaterDetails> getBlockName()
        {
            DAL dal = new DAL();
            dal.DonaterDistrictName = this.DonaterDistrictName;
            List<DALDonaterDetails> details = dal.GetBlockName(); 
            return details;
        }
        public List<DALDonaterDetails> GetNameOfVillage()
        {
            DAL dal = new DAL();
            dal.DonaterBlockName = this.DonaterBlockName;
            List<DALDonaterDetails> details = dal.GetVillageName();
            return details;
        }

        public List<DALDonaterDetails> FindBloodGroupName()
        {
            DAL dal = new DAL();
            dal.DonaterVillageName = this.DonaterVillageName;
            List<DALDonaterDetails> details = dal.GetBloodGroupName();
            return details;
        }
        public DataSet GetfullDetailsAboutDonater()
        {
            DAL dal = new DAL();
            dal.DonaterDistrictName = this.DonaterDistrictName;
            dal.DonaterBlockName = this.DonaterBlockName;
            dal.DonaterVillageName = this.DonaterVillageName;
            dal.DonaterBloodGroup = this.DonaterBloodGroup;
            DataSet details = dal.GetUserAllDetails();
            return details;

        }

        public int RegistrationUserinfo()
        {
            DAL dal = new DAL();
            dal.UserName = this.UserName;
            dal.UserPassword = this.UserPassword;
            dal.UserPhNo = this.UserPhNo;
            dal.Gmailid = this.Gmailid;
           int NewUser= dal.RegisterNewUser();
            return NewUser;
        }
        public int LoginInfo()
        {
            DAL dal = new DAL();
            dal.UserName = this.UserName;
            dal.UserPassword = this.UserPassword;
            int login = dal.Login();
            return login;
        }
    }
}
