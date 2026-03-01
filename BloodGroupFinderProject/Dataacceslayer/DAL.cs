using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace Dataacceslayer
{
    public class DAL:DALDonaterDetails
    {
        public int AddNewDonater()
        {
         string cs= ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
         SqlConnection con = new SqlConnection (cs);
         int rowseffected = 0;
         try
         {
           
             SqlCommand cmd = new SqlCommand("spAddNewDonater", con);
             cmd.CommandType = CommandType.StoredProcedure;
             cmd.Parameters.AddWithValue("@DonaterName", this.DonaterName);
             cmd.Parameters.AddWithValue("@DonaterPHNo", this.DonaterPhNo);
             cmd.Parameters.AddWithValue("@DonaterBloodGroup", this.DonaterBloodGroup);
             cmd.Parameters.AddWithValue("@DonaterAge", this.DonaterAge);
             cmd.Parameters.AddWithValue("@DonaterGmail", this.DonaterGmail);
             cmd.Parameters.AddWithValue("@DistrictName", this.DonaterDistrictName);
             cmd.Parameters.AddWithValue("@BlockName", this.DonaterBlockName);
             cmd.Parameters.AddWithValue("@VillageName", this.DonaterVillageName);
             con.Open();
            rowseffected= cmd.ExecuteNonQuery();
            return rowseffected;

         }
         catch (Exception e)
         {
             return rowseffected;
         }
         finally
         {
             if (con != null)
                 con.Close();
         }
        }
        public List<DALDonaterDetails> GetDonaterDetailsForUpdate()
        {
          string cs= ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
          SqlConnection con = null;
          List<DALDonaterDetails> info = null;
          try
          {
              con = new SqlConnection(cs);
              SqlCommand cmd = new SqlCommand("spGetDonaterDetailForUpdate", con);
              cmd.CommandType = CommandType.StoredProcedure;
              cmd.Parameters.AddWithValue("@PhoneNumber", this.DonaterPhNo);
              info = new List<DALDonaterDetails>();
              con.Open();
             SqlDataReader rdr= cmd.ExecuteReader();
             while (rdr.Read())
             {
                 DALDonaterDetails details = new DALDonaterDetails();
                 details.DonaterId = Convert.ToInt32(rdr["DonaterId"].ToString());
                 details.DonaterName = rdr["DonaterName"].ToString();
                 details.DonaterPhNo = rdr["DonaterPHNo"].ToString();
                 details.DonaterBloodGroup = rdr["DonaterBloodGroup"].ToString();
                 details.DonaterAge = Convert.ToInt32(rdr["DonaterAge"].ToString());
                 details.DonaterGmail = rdr["DonaterGmail"].ToString();
                 details.DonaterDistrictName = rdr["DistrictName"].ToString();
                 details.DonaterBlockName = rdr["BlockName"].ToString();
                 details.DonaterVillageName = rdr["VillageName"].ToString();
                 info.Add(details);

             }
             return info;

          }
          catch (Exception e)
          {
              return info;
          }
          finally
          {
              con.Close();
          }
        }
        public int UpdateDonaterDetails()
        {
           string cs= ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
           SqlConnection con = null;
           int rowseffected = 0;
           try
           {
               con = new SqlConnection(cs);
               SqlCommand cmd = new SqlCommand("spUpdateDonaterDetails", con);
               cmd.CommandType = CommandType.StoredProcedure;
               cmd.Parameters.AddWithValue("@DonaterId", this.DonaterId);
               cmd.Parameters.AddWithValue("@DonaterName", this.DonaterName);
               cmd.Parameters.AddWithValue("@DonaterPHNo", this.DonaterPhNo);
               cmd.Parameters.AddWithValue("@DonaterBloodGroup", this.DonaterBloodGroup);
               cmd.Parameters.AddWithValue("@DonaterAge", this.DonaterAge);
               cmd.Parameters.AddWithValue("@DonaterGmail", this.DonaterGmail);
               cmd.Parameters.AddWithValue("@DistrictName", this.DonaterDistrictName);
               cmd.Parameters.AddWithValue("@BlockName", this.DonaterBlockName);
               cmd.Parameters.AddWithValue("@VillageName", this.DonaterVillageName);
               con.Open();
               rowseffected =cmd.ExecuteNonQuery();
               return rowseffected;

           }
           catch (Exception e)
           {
               return rowseffected;
           }
           finally
           {
               con.Close();

           }
        }

        public List<DALDonaterDetails> GetDistrictName()
        {
          string cs=ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
          SqlConnection con = null;
          List<DALDonaterDetails> Name = null;
          try
          {
              con = new SqlConnection(cs);
              SqlCommand cmd = new SqlCommand("spGetDiatrictSName", con);
              cmd.CommandType = CommandType.StoredProcedure;
              Name = new List<DALDonaterDetails>();
              con.Open();
            SqlDataReader rdr=cmd.ExecuteReader();
            while (rdr.Read())
            {
                DALDonaterDetails dal = new DALDonaterDetails();
                dal.DonaterDistrictName = rdr["DistrictName"].ToString();
                Name.Add(dal);
             
            }
            return Name;
             
          }
          catch(Exception e)
          {
              return Name;
          }
          finally
          {
              con.Close();
          }
        }
        public List<DALDonaterDetails> GetBlockName()
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection con = null;
            List<DALDonaterDetails> Name = null;
            try
            {
                con = new SqlConnection(cs);
                SqlCommand cmd = new SqlCommand("spGetBlocksName", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DistrictName", this.DonaterDistrictName);
                Name = new List<DALDonaterDetails>();
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    DALDonaterDetails dal = new DALDonaterDetails();
                    dal.DonaterBlockName = rdr["BlockName"].ToString();
                    Name.Add(dal);

                }
                return Name;

            }
            catch (Exception e)
            {
                return Name;
            }
            finally
            {
                con.Close();
            }
        }
        public List<DALDonaterDetails> GetVillageName()
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection con = null;
            List<DALDonaterDetails> Name = null;
            try
            {
                con = new SqlConnection(cs);
                SqlCommand cmd = new SqlCommand("spGetVillageNames", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BlockName", this.DonaterBlockName);
                Name = new List<DALDonaterDetails>();
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    DALDonaterDetails dal = new DALDonaterDetails();
                    dal.DonaterVillageName = rdr["VillageName"].ToString();
                    Name.Add(dal);

                }
                return Name;

            }
            catch (Exception e)
            {
                return Name;
            }
            finally
            {
                con.Close();
            }
        }

        public List<DALDonaterDetails> GetBloodGroupName()
        {
            string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
            SqlConnection con = null;
            List<DALDonaterDetails> Name = null;
            try
            {
                con = new SqlConnection(cs);
                SqlCommand cmd = new SqlCommand("spGetBloodGroupUsingVillageNames", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VillageName", this.DonaterVillageName);
                Name = new List<DALDonaterDetails>();
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    DALDonaterDetails dal = new DALDonaterDetails();
                    dal.DonaterBloodGroup = rdr["DonaterBloodGroup"].ToString();
                    Name.Add(dal);

                }
                return Name;

            }
            catch (Exception e)
            {
                return Name;
            }
            finally
            {
                con.Close();
            }
        }

        public DataSet GetUserAllDetails()
        {
          string cs=ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
          SqlConnection con = null;
          DataSet ds = null;
          try
          {
              con = new SqlConnection(cs);
              SqlDataAdapter da = new SqlDataAdapter("spGetDonaterDetailsAccordingToAddressAndBloodGroup", con);
              da.SelectCommand.CommandType = CommandType.StoredProcedure;
              da.SelectCommand.Parameters.AddWithValue("@DistrictName", this.DonaterDistrictName);
              da.SelectCommand.Parameters.AddWithValue("@BlockName", this.DonaterBlockName);
              da.SelectCommand.Parameters.AddWithValue("@VillageName", this.DonaterVillageName);
              da.SelectCommand.Parameters.AddWithValue("@BloodGroup", this.DonaterBloodGroup);
              ds = new DataSet();
              da.Fill(ds);
              return ds;
          }
          catch (Exception e)
          {
              return ds;
          }
          finally
          {
              con.Close();
          }
        }

        public int RegisterNewUser()
        {
          string cs=ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
          SqlConnection con = null;
          int rowseffected = 0;
          try
          {
              con = new SqlConnection(cs);
              SqlCommand cmd = new SqlCommand("spUserRegistration", con);
              cmd.CommandType = CommandType.StoredProcedure;
              cmd.Parameters.AddWithValue("@UserName", this.UserName);
              cmd.Parameters.AddWithValue("@Userpassword", this.UserPassword);
              cmd.Parameters.AddWithValue("@MobileNo", this.UserPhNo);
              cmd.Parameters.AddWithValue("@Gmail", this.Gmailid);
              con.Open();
              rowseffected = cmd.ExecuteNonQuery();
              return rowseffected;

          }
          catch (Exception e)
          {
              return rowseffected;
          }
          finally
          {
              con.Close();
          }
        }

        public int Login()
        {
         string cs=   ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
         SqlConnection con = null;
         int rows = 0;
         try
         {
             con = new SqlConnection(cs);
             SqlCommand cmd = new SqlCommand("spLogin", con);
             cmd.CommandType = CommandType.StoredProcedure;
             cmd.Parameters.AddWithValue("@UserName", this.UserName);
             cmd.Parameters.AddWithValue("@UserPassword", this.UserPassword);
             con.Open();
             rows =Convert.ToInt32( cmd.ExecuteScalar());
             return rows;

         }
         catch (Exception e)
         {
             return rows;
         }
         finally
         {
             con.Close();
         }


        }
    }
}
