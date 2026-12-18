using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

using KTrain12306.Model;
using Windows.Web.Http;
using Newtonsoft.Json.Linq;

namespace KTrain12306.Util
{
    public class OrderUtils
    {
        private Windows.Web.Http.HttpClient httpClient;
        public OrderUtils()
        {
            httpClient = new Windows.Web.Http.HttpClient();
        }
        public async Task<List<OrderDTO>> GetOrderList(int pageIndex = 0)
        {
            DateTime beginDate = DateTime.Today.AddDays(-30);
            string url = "https://kyfw.12306.cn/otn/queryOrder/queryMyOrder";

            Dictionary<string,string> content = new Dictionary<string, string>
            {
                ["come_from_flag"] = "my_order",
                ["pageIndex"] = pageIndex.ToString(),
                ["pageSize"] = "8",
                ["query_where"] = "G", //G ：待出行 H:历史
                ["queryStartDate"] = beginDate.ToString("yyyy-MM-dd"),
                ["queryEndDate"] = DateTime.Today.ToString("yyyy-MM-dd"),
                ["queryType"] = "1",
                ["sequeue_train_name"]=""
            };
            var payload = new HttpFormUrlEncodedContent(content.Select(kvp => new KeyValuePair<string, string>(kvp.Key, kvp.Value)));
            var response = await httpClient.PostAsync(new Uri(url), payload);

            if (response.IsSuccessStatusCode)
            {
                try
                {
                    var json = JObject.Parse(await response.Content.ReadAsStringAsync());
                    var data = json["data"]["OrderDTODataList"].ToObject<List<OrderDTO>>();
                    return data;
                }catch(Exception e)
                {
                    throw e;
                }
                
            }
            else
            {
                throw new Exception("httpCode:" + response.StatusCode);
            }
        }
    }
}
