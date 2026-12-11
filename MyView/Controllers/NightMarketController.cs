using Microsoft.AspNetCore.Mvc;
using MyView.Models;


namespace MyView.Controllers
{
    //1.2.2 撰寫NightMarket Controller的Index Action 
    public class NightMarketController : Controller
    {
        //5.1.1  將所有的陣列資料直接寫在Class裡，讓所有成員都能直接存取，避免在每個Action裡都要重複寫一次陣列資料
        //Data Source
        string[] nid = { "A01", "A02", "A03", "A04", "A05", "A06", "A07" };
        string[] name = { "瑞豐夜市", "新堀江商圈", "六合夜市", "青年夜市", "花園夜市", "大東夜市", "武聖夜市" };
        string[] address = { "813高雄市左營區裕誠路", "800高雄市新興區玉衡里", "800台灣高雄市新興區六合二路",
                "80652高雄市前鎮區凱旋四路758號", "台南市北區海安路三段533號", "台南市東區林森路一段276號",
                "台南市中西區武聖路69巷42號" };

        //5.1.2  建立一個Private方法GetData(int index)，用來處理從Array裡取出對應的NightMarket物件
        private NightMarket GetData(int index)
        {
            NightMarket nightMarket = new NightMarket();
            nightMarket.NightMarketID = nid[index];
            nightMarket.NightMarketName = name[index];
            nightMarket.NightMarketAddress = address[index];
            return nightMarket;
        }

        //5.1.3  建立一個Private方法GetData()，用來處理應的NightMarket物件並放入List裡
        private List<NightMarket> GetData()
        {
            List<NightMarket> nightMarketList = new List<NightMarket>();
            for (int i = 0; i < nid.Length; i++)
            {
                nightMarketList.Add(GetData(i));
            }
            return nightMarketList;
        }

        public IActionResult Index()
        {
            //Data Source
            //string[] id = { "A01", "A02", "A03", "A04", "A05", "A06", "A07" };
            //string[] name = { "瑞豐夜市", "新堀江商圈", "六合夜市", "青年夜市", "花園夜市", "大東夜市", "武聖夜市" };
            //string[] address = { "813高雄市左營區裕誠路", "800高雄市新興區玉衡里", "800台灣高雄市新興區六合二路",
            //    "80652高雄市前鎮區凱旋四路758號", "台南市北區海安路三段533號", "台南市東區林森路一段276號",
            //    "台南市中西區武聖路69巷42號" };

            //1.2.3 在Index Action裡用陣列模擬從資料庫撈出來的資料(Data source)，並把資料餵給NightMarket物件
            //List<NightMarket> nightMarketList = new List<NightMarket>();

            //for (int i = 0; i < id.Length; i++)
            //{
            //    NightMarket nightMarket = new NightMarket();  //用NightMarket類別建構出NightMarket物件,取名叫nightMarket
            //    nightMarket.NightMarketID = id[i];
            //    nightMarket.NightMarketName = name[i];
            //    nightMarket.NightMarketAddress = address[i];

            //    //1.2.4 把NightMarket物件餵給List物件(因為有多筆NightMarket資料)
            //    nightMarketList.Add(nightMarket);  //把nightMarket物件加入到nightMarketList裡
            //}
         

            return View(GetData());//1.2.5 把List物件傳到View

        }

        public IActionResult IndexRWD()
        {
            //Data Source
            //string[] id = { "A01", "A02", "A03", "A04", "A05", "A06", "A07" };
            //string[] name = { "瑞豐夜市", "新堀江商圈", "六合夜市", "青年夜市", "花園夜市", "大東夜市", "武聖夜市" };
            //string[] address = { "813高雄市左營區裕誠路", "800高雄市新興區玉衡里", "800台灣高雄市新興區六合二路",
            //    "80652高雄市前鎮區凱旋四路758號", "台南市北區海安路三段533號", "台南市東區林森路一段276號",
            //    "台南市中西區武聖路69巷42號" };


            // List<NightMarket> nightMarketList = new List<NightMarket>();

            //for (int i = 0; i < id.Length; i++)
            //{
            //    NightMarket nightMarket = new NightMarket();  //用NightMarket類別建構出NightMarket物件,取名叫nightMarket
            //    nightMarket.NightMarketID = id[i];
            //    nightMarket.NightMarketName = name[i];
            //    nightMarket.NightMarketAddress = address[i];


            //    nightMarketList.Add(nightMarket);  //把nightMarket物件加入到nightMarketList裡
            //}

          
            return View(GetData());

        }

        //只顯示某一筆夜市資料的詳細資訊
        public IActionResult Details(string id)
        {
            //Data Source
            //string[] nid = { "A01", "A02", "A03", "A04", "A05", "A06", "A07" };
            //string[] name = { "瑞豐夜市", "新堀江商圈", "六合夜市", "青年夜市", "花園夜市", "大東夜市", "武聖夜市" };
            //string[] address = { "813高雄市左營區裕誠路", "800高雄市新興區玉衡里", "800台灣高雄市新興區六合二路",
            //    "80652高雄市前鎮區凱旋四路758號", "台南市北區海安路三段533號", "台南市東區林森路一段276號",
            //    "台南市中西區武聖路69巷42號" };

            //在nid陣列裡找id的索引值
            int index = Array.IndexOf(nid, id);

            //NightMarket nm = new NightMarket();
            //nm.NightMarketID = nid[index];
            //nm.NightMarketName = name[index];
            //nm.NightMarketAddress = address[index];

           // NightMarket nm = GetData(index);  

            return View(GetData(index));
        }

        //1.5.1 在NightMarketController裡建立兩個Create Action

        public IActionResult Create()
        { 
            return View();
        }


        [HttpPost]//1.5.2 標註[HttpPost]在Create Action上，表示這個Action是用來處理表單提交的POST請求
        public IActionResult Create(NightMarket nightMarket)
        {

            //這裡就是要寫入資料庫的程式碼

            return RedirectToAction("Index");

        }

        //4.2.1  在NightMarketController裡建立Edit Action
        public IActionResult Edit(string id)
        {
            //4.2.2  撰寫Edit Action內容
            //接收一個id參數，並把這個參數當作索引值從Array裡取出對應的NightMarket物件，再把這個物件傳到Edit View
            //Data Source
            //string[] nid = { "A01", "A02", "A03", "A04", "A05", "A06", "A07" };
            //string[] name = { "瑞豐夜市", "新堀江商圈", "六合夜市", "青年夜市", "花園夜市", "大東夜市", "武聖夜市" };
            //string[] address = { "813高雄市左營區裕誠路", "800高雄市新興區玉衡里", "800台灣高雄市新興區六合二路",
            //    "80652高雄市前鎮區凱旋四路758號", "台南市北區海安路三段533號", "台南市東區林森路一段276號",
            //    "台南市中西區武聖路69巷42號" };

            //在nid陣列裡找id的索引值
            int index = Array.IndexOf(nid, id);

            //NightMarket nm = new NightMarket();
            //nm.NightMarketID = nid[index];
            //nm.NightMarketName = name[index];
            //nm.NightMarketAddress = address[index];
           //NightMarket nm = GetData(index);

            return View(GetData(index));
        }

        //4.2.8  在NightMarketController裡建立一個Post的Edit Action，並標註[HttpPost]，用來接收Edit View表單提交的資料（模擬回寫資料庫內的動作）
        [HttpPost]
        public IActionResult Edit(NightMarket nightMarket,string id)
        {

            //這裡就是要寫入資料庫的程式碼


            return RedirectToAction("Index");  //導到指定的Action

        }

        //4.3.1  在NightMarketController裡建立Delete Action
        public IActionResult Delete(string id)
        {
            //4.3.2  撰寫Delete Action內容
            //接收一個id參數，並把這個參數當作索引值從Array裡取出對應的NightMarket物件，再把這個物件傳到Delete View

            //Data Source
            //string[] nid = { "A01", "A02", "A03", "A04", "A05", "A06", "A07" };
            //string[] name = { "瑞豐夜市", "新堀江商圈", "六合夜市", "青年夜市", "花園夜市", "大東夜市", "武聖夜市" };
            //string[] address = { "813高雄市左營區裕誠路", "800高雄市新興區玉衡里", "800台灣高雄市新興區六合二路",
            //    "80652高雄市前鎮區凱旋四路758號", "台南市北區海安路三段533號", "台南市東區林森路一段276號",
            //    "台南市中西區武聖路69巷42號" };

            //在nid陣列裡找id的索引值
            int index = Array.IndexOf(nid, id);

            //NightMarket nm = new NightMarket();
            //nm.NightMarketID = nid[index];
            //nm.NightMarketName = name[index];
            //nm.NightMarketAddress = address[index];

           // NightMarket nm = GetData(index);
            return View(GetData(index));
        }

        //4.3.8  建立一個新的DeleteConfirmed Action，並標註[HttpPost]，用來接收Delete View表單提交的資料（模擬回寫資料庫內的動作）
        [HttpPost]
        public IActionResult DeleteConfirmed(string NightMarketID)
        {

            //這裡就是要寫入資料庫的程式碼


            return RedirectToAction("Index");  //導到指定的Action

        }




        public IActionResult RazorTest()
        {
            return View();
        }
    }
}
