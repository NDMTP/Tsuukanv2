using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tsuukan_v2.MSSQL.DAT;

namespace tsuukan_v2.Classes
{
    public class JissekiManager
    {
        public static int RegisterJisseki(
            string tantoID,
            string tantoName,
            int nextTsuukan,
            int lastTsuukan,
            string yoteiTime,
            string tanto1,
            string tantoName1,
            string tanto2,
            string tantoName2,
            int alertCount3)
        {
            // 1. Kiểm tra lượt 通函 còn cần thực hiện không
            if (nextTsuukan > lastTsuukan)
            {
                return -1;
            }

            // 2. Lấy thời gian hiện tại
            DateTime nowDt = DateTime.Now;

            // 3. Tính thời gian chênh lệch
            TimeSpan difTime =
                nowDt - DateTime.Parse(yoteiTime);

            // 4. Xác định có thực hiện trễ hay không
            string overFlg;

            if (difTime.TotalMinutes >= alertCount3)
            {
                overFlg = "1";
            }
            else
            {
                overFlg = "0";
            }

            // 5. Tạo đối tượng thực績
            var data = new tsuukan_v2.MSSQL.DAT.OBJ.dat_jisseki();

            data.jsk_date = nowDt.ToString("yyyy/MM/dd");
            data.jsk_timing = (short)nextTsuukan;
            data.jsk_yotei_time = yoteiTime;

            data.jsk_tanto1 = tanto1;
            data.jsk_tanto1_name = tantoName1;

            data.jsk_tanto2 = tanto2;
            data.jsk_tanto2_name = tantoName2;

            data.jsk_check_person = tantoID;
            data.jsk_check_person_name = tantoName;

            data.jsk_jikko_time = nowDt.ToString("HH:mm");
            data.jsk_overFlg = overFlg;

            // 6. Đăng ký vào Database
            return dat_jisseki.Insert(data);
        }
    }
}
