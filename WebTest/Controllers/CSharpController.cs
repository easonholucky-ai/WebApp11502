using Microsoft.AspNetCore.Mvc;

namespace WebTest.Controllers
{
    public class CSharpController : Controller
    {
        //類別裡的方法
        public string MyFirstCSharp()
        {
            return "Hello, World!";
        }

        //數值型態
        public void Number()
        {
            //整數型態
            int a = 123;  //32位元帶正負號整數
            short b = 123; //16位元帶正負號整數
            long c = 123; //64位元帶正負號整數

            //浮點數型態
            float d = 12.23f;  //單精準度浮點數
            double e = 12.23;  //倍精準度浮點數
        }


        //文字型態
        public void Text()
        {
            //字元型態
            char ch = 'A'; //單一字元,使用單引號

            //字串型態
            string str = "Hello C#!"; //字串,使用雙引號
        }

        //運算式
        public string Statement()
        {
            int a = 1234;
            a += 10;  //等同於 a = a + 10
            a++;  //等同於 a = a + 1, +=1

            return "a變數的值為" + a;
        }

        //有參數的method
        public string IfStatement(int score)
        {
            if (score >= 90 && score <= 100)
            {
                return "優等";
            }
            if (score >= 80)
            {
                return "甲等";
            }
            if (score >= 70)
            {
                return "乙等";
            }
            if (score >= 60)
            {
                return "丙等";
            }
            if (score >= 0 && score < 60)
                return "丁等";


            return "請輸入0~100的整數值!!";

        }


        public string SwitchStatement(int score)
        {
            int s = score / 10;  //  94/10=>9

            switch (s)
            {
                case 10:
                case 9:
                    return "優等";
                case 8:
                    return "甲等";
                case 7:
                    return "乙等";
                case 6:
                    return "丙等";
                case 5:
                case 4:
                case 3:
                case 2:
                case 1:
                case 0:
                    return "丁等";

            }


            return "請輸正0~100的整數值!!";

        }

        public void ForStatement()
        {
            string[] Rainbow = { "紅", "橙", "黃", "綠", "藍", "靛", "紫" };

            string[] RainbowColor = { "Red", "Orange", "Yellow", "Green", "Blue", "Indigo", "Violet" };

            string result = "";

            for (int i = 0; i < Rainbow.Length; i++)
            {
                //result += Rainbow[i]+ RainbowColor[i];

                //result += "<span style='color:"+RainbowColor[i]+"'>" + Rainbow[i]+"</span>";

                result += $"<span style='color:{RainbowColor[i]}'>{Rainbow[i]}</span>";




            }

            Response.ContentType = "text/html; charset=utf-8";
            Response.WriteAsync(result);

            //return result;

        }

        //while敘述
        public int WhileStatement()
        {
            int n = 1, sum = 0;

            while (n <= 1000)
            {
                sum += n;
                n++;
            }


            return sum;
        }


        //do...while敘述
        public int DoWhileStatement()
        {
            int n = 1, sum = 0;

            do
            {
                sum += n;
                n++;
            } while (n <= 1000);


            return sum;
        }
    }
}
