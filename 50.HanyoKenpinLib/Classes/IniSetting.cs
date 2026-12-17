using SmtLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HanyoKenpinLib.Classes
{
    public class IniSetting
    {
        private IniSetting() { }


        public static string section_Common = "Common";
         
        //public static bool Common_IsPrintPreView { get { return GetIni_bool("Common", "IsPrintPreView"); } }

        //public static string Common_ScannerComPort { get { return GetIni_String("Common", "ScannerComPort"); } }


        public static int Common_IsInputUser() { 
             return GetIni_int("Common", "IsInputUser"); 
        } 
    
        public static int Common_IsAdmin() { 
             return GetIni_int("Common", "IsAdmin"); 
        } 
        public static string Kenpin_ErrorSoundFile() { 
             return GetIni_string("Kenpin", "ErrorSoundFile"); 
        } 
        public static string Kenpin_SuccessSoundFile() { 
             return GetIni_string("Kenpin", "SuccessSoundFile"); 
        } 

        private static string GetIni_string(string section, string key, string defaultValue = ""){ 
        
            ClsIni Instance = new ClsIni("setting.ini");
            return Instance.GetString(section, key, defaultValue);
        
        }
        private static bool GetIni_bool(string section, string key){ 
        
            ClsIni Instance = new ClsIni("setting.ini");
            return Instance.GetBoolean(section, key);
        
        }
        private static int GetIni_int(string section, string key, int defaultValue=0){ 
        
            ClsIni Instance = new ClsIni("setting.ini");
            return Instance.GetInteger(section, key, defaultValue);
        
        }
     
    }
}
