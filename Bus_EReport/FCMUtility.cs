using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Bus_EReport
{
    public class FCMUtility
    {
        public static void SendFCM_Msg(string Code,string Mode)
        {
            try
            {

                string MessageCnt = string.Empty;
                if(Mode == "Doctor_Master")
                {
                    MessageCnt = "Doctor Master Updated. Kindly Sync it.$DR-" + Code.ToString();
                }
                else if (Mode == "All_Master")
                {
                    MessageCnt = "Master Updated. Kindly Sync it.$AMS-" + Code.ToString();
                }
                else if (Mode == "Territory")
                {
                    MessageCnt = "Cluster Master Updated.Kindly Sync it.$TM-" + Code.ToString();
                }
                DataSet dsFCM_Token = new DataSet();
                Territory terr = new Territory();
                dsFCM_Token = terr.Get_AccessToken(Code.ToString());
                if (dsFCM_Token.Tables[0].Rows.Count > 0)
                {
                    var deviceRegId = dsFCM_Token.Tables[0].Rows[0]["DeviceRegId"].ToString();
                    if (!string.IsNullOrEmpty(deviceRegId))
                    {
                        var httpClient = new HttpClient();
                        var fcmHelper = new FCMHelper(httpClient);
                        var request = new FCMHelper.FCMRequest
                        {
                            DeviceType = "Android",
                            Message = MessageCnt,
                            iOS_Message = "-",
                            Title = "SANSFE",
                            FCMToken = deviceRegId
                        };
                        fcmHelper.CallSendNotificationApi(request);
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
