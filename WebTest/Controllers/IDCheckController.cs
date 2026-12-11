using Microsoft.AspNetCore.Mvc;

namespace WebTest.Controllers
{
    public class IDCheckController : Controller
    {
        //Action
        public IActionResult Index()
        {
            return View();
        }

        //用C#寫一個檢查身分證字號是否合法
        //讓使用者可以從 url 傳入一個字串參數 id
        //用程式判斷這個 id 是否符合身分證字號的規則
        //若合法回傳 "合法的身分證字號",反之則回傳 "不合法的身分證字號"
        //http://localhost:XXXX/IDCheck/IDNumberCheck?id=A123456789

        const string letters = "ABCDEFGHJKLMNPQRSTUVXYWZIO";

        public string IDNumberCheck(string id)
        {
            string errorMessage = "不合法的身分證字號";

            //一、檢查長度是不是10碼
            if (CheckLength(id))
            {
                return errorMessage;
            }

            //二、檢查格式是否正確
            if (CheckFormat(id))
            {
                return errorMessage;
            }

            //三、檢查是否符合身分證字號規則
            if (CheckIDRule(id))
            {
                return errorMessage;
            }

            return "合法的身分證字號";
        }




        private bool CheckLength(string id)
        {
            //一、檢查長度是不是10碼
            if (id.Length != 10)
            {
                return true;
            }


            return false;


        }


        private bool CheckFormat(string id)
        {
            //二、檢查格式是否正確
            //const string letters = "ABCDEFGHJKLMNPQRSTUVXYWZIO";

            //1.檢查第一碼是否為大寫英文字母
            if (letters.IndexOf(id[0]) == -1)
            {
                return true;
            }

            //2.檢查第二碼是否為1或2
            if (id[1] != '1' && id[1] != '2')
            {
                return true;
            }

            //3.檢查後面8碼是否都是數字
            for (int i = 2; i < 10; i++)
            {
                if (!(id[i] >= '0' && id[i] <= '9'))
                {
                    return true;
                }
            }

            return false;
        }


        private bool CheckIDRule(string id)
        {
            //三、檢查是否符合身分證字號規則
            //const string letters = "ABCDEFGHJKLMNPQRSTUVXYWZIO";

            int letterNum = letters.IndexOf(id[0]) + 10;

            int n1 = letterNum / 10;
            int n2 = letterNum % 10;

            //int sum = n1 + n2 * 9 + (id[1] - '0') * 8 + (id[2] - '0') * 7 + (id[3] - '0') * 6 
            //    + (id[4] - '0') * 5 + (id[5] - '0') * 4 + (id[6] - '0') * 3 + (id[7] - '0') * 2 + (id[8] - '0') * 1 + (id[9] - '0');

            int sum = n1 + n2 * 9;

            for (int i = 1; i < 9; i++)
            {
                sum += (id[i] - '0') * (9 - i);
            }

            sum += (id[9] - '0');



            if (sum % 10 != 0)
            {
                return true;
            }

            return false;
        }




    }
}
