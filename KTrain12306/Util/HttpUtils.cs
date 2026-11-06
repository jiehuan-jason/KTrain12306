using System;
using System.Collections.Generic;
using System.Diagnostics; // 用于 Debug.WriteLine
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Web.Http;
using Windows.Web.Http.Filters; // 使用 Windows.Web.Http.Filters for HttpBaseProtocolFilter

namespace KTrain12306.Util
{
    public class StoredCookie
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Domain { get; set; }
        public string Path { get; set; }
        // 可以添加 Expires、Secure 等其他属性
    }
    public class HttpUtils
    {
        // 用于持久化存储 Cookies 的文件名
        private const string CookieFileName = "cookies.json";

        // 获取 HttpClient 实例，用于管理 Cookies
        private HttpBaseProtocolFilter _httpClientFilter;
        private Windows.Web.Http.HttpClient _httpClient;

        public HttpUtils()
        {
            _httpClientFilter = new HttpBaseProtocolFilter();
            _httpClient = new Windows.Web.Http.HttpClient(_httpClientFilter);
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36");

        }

        public async Task<string> PostDataAndGetCookies(string url, Dictionary<string, string> formData)
        {
            try
            {
                var uri = new Uri(url);
                await LoadCookiesAsync(uri.Host);
                // 准备 form-data
                // 这里使用 FormUrlEncodedContent 适用于简单的键值对
                var content = new HttpFormUrlEncodedContent(formData.Select(kvp => new KeyValuePair<string, string>(kvp.Key, kvp.Value)));

               
                // 发送 POST 请求
                var response = await _httpClient.PostAsync(uri, content);

                // 检查请求是否成功
                response.EnsureSuccessStatusCode(); // 如果状态码不是 2xx，会抛出异常

                // 获取返回值
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"请求成功，返回数据: {responseBody}");

                // 获取并持久化存储 Cookies
                await SaveCookiesAsync(uri.Host);

                return responseBody;
            }
            catch (System.Net.Http.HttpRequestException ex)
            {
                Debug.WriteLine($"请求过程中发生 HTTP 错误: {ex.Message}");
                return $"错误: {ex.Message}";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"请求过程中发生错误: {ex.Message}");
                return $"错误: {ex.Message}";
            }
        }

        public async Task<string> PostDataAndGetCookies(string url, Uri referer, Dictionary<string, string> formData)
        {
            try
            {
                var uri = new Uri(url);
                await LoadCookiesAsync(uri.Host);
                // 准备 form-data
                // 这里使用 FormUrlEncodedContent 适用于简单的键值对
                var content = new HttpFormUrlEncodedContent(formData.Select(kvp => new KeyValuePair<string, string>(kvp.Key, kvp.Value)));

                
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, uri);
                request.Headers.Referer = referer;
                request.Headers.Append("Origin", "https://kyfw.12306.cn");
                request.Content = new HttpFormUrlEncodedContent(formData);
                // 发送 POST 请求
                var response = await _httpClient.SendRequestAsync(request);

                // 检查请求是否成功
                response.EnsureSuccessStatusCode(); // 如果状态码不是 2xx，会抛出异常

                // 获取返回值
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"请求成功，返回数据: {responseBody}");


                // 获取并持久化存储 Cookies
                await SaveCookiesAsync(uri.Host);

                return responseBody;
            }
            catch (System.Net.Http.HttpRequestException ex)
            {
                Debug.WriteLine($"请求过程中发生 HTTP 错误: {ex.Message}");
                return $"错误: {ex.Message}";
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"请求过程中发生错误: {ex.Message}");
                return $"错误: {ex.Message}";
            }
        }

        /// <summary>
        /// 将当前 HttpClient 中的 Cookies 持久化存储到文件。
        /// </summary>
        public async Task SaveCookiesAsync(String host)
        {
            try
            {
                // Dictionary<string, StoredCookie> 存储方式，以便按名称查找和更新
                Dictionary<string, StoredCookie> allCookies = new Dictionary<string, StoredCookie>();
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;

                try
                {
                    StorageFile cookieFile = await localFolder.GetFileAsync(CookieFileName);
                    string existingJson = await FileIO.ReadTextAsync(cookieFile);
                    var loadedList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<StoredCookie>>(existingJson);
                    // 将 List 转换为 Dictionary for easier updates
                    allCookies = loadedList?.ToDictionary(c => c.Name) ?? new Dictionary<string, StoredCookie>();
                }
                catch (FileNotFoundException) { /* 正常，文件不存在 */ }
                catch (Exception ex) { Debug.WriteLine($"读取现有 Cookies 时发生错误: {ex.Message}"); }

                var currentCookies = _httpClientFilter.CookieManager.GetCookies(new Uri("https://" + host));
                foreach (var cookie in currentCookies)
                {
                    allCookies[cookie.Name] = new StoredCookie
                    {
                        Name = cookie.Name,
                        Value = cookie.Value,
                        Domain = cookie.Domain,
                        Path = cookie.Path // 保存 Domain 和 Path
                    };
                }

                // 序列化回 List 以便 Json.NET 正确处理
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(allCookies.Values.ToList());
                var cookieFileNew = await localFolder.CreateFileAsync(CookieFileName, CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteTextAsync(cookieFileNew, json);

                Debug.WriteLine($"Cookies 已保存到 {CookieFileName}");
            }
            catch (Exception ex) { Debug.WriteLine($"保存 Cookies 时发生错误: {ex.Message}"); }
        }

        /// <summary>
        /// 从文件中加载持久化的 Cookies 到 HttpClient。
        /// </summary>
        public async Task LoadCookiesAsync(string host)
        {
            try
            {
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile cookieFile = await localFolder.GetFileAsync(CookieFileName);
                string json = await FileIO.ReadTextAsync(cookieFile);

                var loadedList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<StoredCookie>>(json);

                if (loadedList != null)
                {
                    foreach (var storedCookie in loadedList)
                    {
                        // 使用保存的 Domain 和 Path
                        var httpCookie = new Windows.Web.Http.HttpCookie(storedCookie.Name, storedCookie.Domain, storedCookie.Path);
                        httpCookie.Value = storedCookie.Value;
                        _httpClientFilter.CookieManager.SetCookie(httpCookie);
                    }
                }
                Debug.WriteLine($"Cookies 已从 {CookieFileName} 加载。");
            }
            catch (FileNotFoundException) { Debug.WriteLine($"Cookie 文件 {CookieFileName} 不存在，无需加载。"); }
            catch (Exception ex) { Debug.WriteLine($"加载 Cookies 时发生错误: {ex.Message}"); }
        }
    }
}