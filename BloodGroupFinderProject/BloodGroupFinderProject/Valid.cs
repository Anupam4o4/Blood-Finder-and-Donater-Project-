using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BloodGroupFinderProject
{
    public class Valid
    {
        public static bool CheckName(string Name)
        {
            if (Name == null || Name == string.Empty)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static bool CheckPassWors(string Password)
        {
            if (CheckName(Password))
            {
                if (Password.Length == 4)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        public static bool CheckPhNo(string Number)
        {
            if (CheckName(Number))
            {
                if (Number.Length == 10)
                {
                    try
                    {
                        Convert.ToDouble(Number);
                        return true;
                    }
                    catch (Exception e)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

        }
        public static bool CheckEmail(string Email)
        {
            if (CheckName(Email))
            {
                if (Email.Contains("@"))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;

            }
        }
        public static bool CheckAddress(string Address)
        {
            if (CheckName(Address))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckGroup(string Group)
        {
            if (CheckName(Group))
            {
                if (Group == "AB+" || Group == "AB" || Group == "A+" || Group == "B+" || Group == "AB-" || Group == "O+" || Group == "O-")
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
    }
