using KTrain12306.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// https://go.microsoft.com/fwlink/?LinkId=234238 上介绍了“空白页”项模板

namespace KTrain12306.Pages
{
    /// <summary>
    /// 可用于自身或导航至 Frame 内部的空白页。
    /// </summary>
    public sealed partial class LoginPage : Page
    {
        String SM4Key = "tiekeyuankp12306";

        public LoginPage()
        {
            this.InitializeComponent();
        }

        private void NavLinksList_ItemClick(object sender, ItemClickEventArgs e)
        {
            StackPanel click = (StackPanel)e.ClickedItem;
            switch (click.Name)
            {
                case "menu":
                    splitView.IsPaneOpen = !splitView.IsPaneOpen;
                    break;
                case "home":
                    break;
                case "time":
                    Frame.Navigate(typeof(SaleTimeQueryPage));
                    break;
                case "person":
                    Frame.Navigate(typeof(LoginPage));
                    break;
                case "about":
                    Frame.Navigate(typeof(AboutPage));
                    break;
            }
        }

        private async void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (username_input.Text != "" && password_input.Password != "")
            {
                initVerifyCodeDialog();
                
                var option = await VerifyCodeDialog.ShowAsync();
                if (VerifyCodeInput.Text != "")
                {
                    WarnText.Visibility = Visibility.Collapsed;
                    if (option == ContentDialogResult.Secondary)
                    {
                        var client = new Util.HttpUtils();

                        string url = "https://kyfw.12306.cn/passport/web/login";
                        string pass = "@"+Util.SM4Util.EncryptECB(password_input.Password, SM4Key);
                        var formData = new Dictionary<string, string>
                    {
                        { "sessionId", ""},
                        { "sig", "" },
                        { "if_check_slide_passcode_token", ""},
                        { "checkMode", "0" },
                        { "randCode", VerifyCodeInput.Text },
                        { "username", username_input.Text },
                        { "password", pass },
                        { "appid", "otn" }
                    };

                        string response = await client.PostDataAndGetCookies(url, formData);
                        if (response != "" && response != null)
                        {
                            JObject jsonObj = JObject.Parse(response);
                            if (!jsonObj["result_code"].ToString().Equals("0"))
                            {
                                VerifyCodeDialog.Hide();

                                ShowErrorDialog(jsonObj["result_message"].ToString());
                            }
                            else
                            {
                                String uamtk = jsonObj["uamtk"].ToString(); 
                                url = "https://kyfw.12306.cn/passport/web/auth/uamtk";
                                formData = new Dictionary<string, string>
                                {
                                    { "appid", "otn" }
                                };
                                response = await client.PostDataAndGetCookies(url, new Uri("https://kyfw.12306.cn/otn/passport?redirect=/otn/login/userLogin"), formData);
                                jsonObj = JObject.Parse(response);
                                if (!jsonObj["result_code"].ToString().Equals("0"))
                                {
                                    VerifyCodeDialog.Hide();

                                    ShowErrorDialog(jsonObj["result_message"].ToString());
                                }
                                else
                                {
                                    String newapptk = jsonObj["newapptk"].ToString();
                                    url = "https://kyfw.12306.cn/otn/uamauthclient";
                                    formData = new Dictionary<string, string>
                                    {
                                        { "tk", newapptk }
                                    };
                                    response = await client.PostDataAndGetCookies(url, new Uri("https://kyfw.12306.cn/otn/passport?redirect=/otn/login/userLogin"), formData);
                                    jsonObj = JObject.Parse(response);
                                    if (!jsonObj["result_code"].ToString().Equals("0"))
                                    {
                                        VerifyCodeDialog.Hide();

                                        ShowErrorDialog(jsonObj["result_message"].ToString());
                                    }
                                    else
                                    {
                                        url = "https://kyfw.12306.cn/otn/login/conf";
                                        formData = new Dictionary<string, string>
                                        {
                                        };
                                        response = await client.PostDataAndGetCookies(url, new Uri("https://kyfw.12306.cn/otn/view/index.html"), formData);
                                        url = "https://kyfw.12306.cn/otn/index/initMy12306Api";
                                        var apiInfo = await client.PostDataAndGetCookies(url, new Uri("https://kyfw.12306.cn/otn/view/index.html"), formData);
                                        jsonObj = JObject.Parse(response);
                                        var apiJsonObj = JObject.Parse(apiInfo);
                                        ApplicationData.Current.LocalSettings.Values["IsLogin"] = true;
                                        VerifyCodeDialog.Hide();

                                        await new OrderUtils().GetOrderList();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        WarnText.Text = "未输入验证码";
                        WarnText.Visibility = Visibility.Visible;
                    }
                }
                
            }
            else
            {
                ShowErrorDialog("请输入手机号和密码!");
            }

                
        }

        private async void GetVerifyCode_Click(object sender, RoutedEventArgs e)
        {
            WarnText.Visibility = Visibility.Collapsed;
            var client = new Util.HttpUtils();

            string url = "https://www.12306.cn/index/otn/login/conf";
            var formData = new Dictionary<string, string>
                {
                };

            var response = await client.PostDataAndGetCookies(url, formData);

            url = "https://kyfw.12306.cn/passport/web/auth/uamtk-static";
            formData = new Dictionary<string, string>
                {
                    { "appid", "otn" }
                };

            response = await client.PostDataAndGetCookies(url, formData);

            url = "https://kyfw.12306.cn/passport/web/checkLoginVerify";
            formData = new Dictionary<string, string>
                {
                    { "username", username_input.Text},
                    { "appid", "otn" }
                };

            response = await client.PostDataAndGetCookies(url, formData);
            if (UserIDInput.Text != "")
            {
                url = "https://kyfw.12306.cn/passport/web/getMessageCode";
                formData = new Dictionary<string, string>
                    {
                        { "appid", "otn" },
                        { "username", username_input.Text},
                        { "castNum", UserIDInput.Text }
                    };
                response = await client.PostDataAndGetCookies(url, formData);
                var jsonObj = JObject.Parse(response);
                if (int.Parse(jsonObj["result_code"].ToString()) == 0)
                {
                    GetVerifyCode.Content = "已发送";
                    GetVerifyCode.IsEnabled = false;
                }
                else
                {
                    WarnText.Text = jsonObj["result_message"].ToString();
                    WarnText.Visibility = Visibility.Visible;
                }
            }
            else
            {
                WarnText.Text = "未输入身份证后四位！";
                WarnText.Visibility = Visibility.Visible;
            }
            

            
            /*ContentDialog getVerifyDialog = new ContentDialog()
            {
                Title = "No wifi connection",
                Content = "Check connection and try again.",
                CloseButtonText = "Ok"
            };

            await getVerifyDialog.ShowAsync();*/
        }


        private async void ShowErrorDialog(String errorMessage)
        {
            ContentDialog errorDialog = new ContentDialog()
            {
                Title = "错误",
                Content = errorMessage,
                CloseButtonText = "关闭"
            };

            await errorDialog.ShowAsync();
        }

        private void initVerifyCodeDialog()
        {
            VerifyCodeInput.Text = "";
            GetVerifyCode.Content = "获取验证码";
            GetVerifyCode.IsEnabled = true;
            UserIDInput.Text = "";
            WarnText.Visibility = Visibility.Collapsed;
            WarnText.Text = "";
            VerifyCodeDialog.Visibility = Visibility.Visible;
        }
    }
}
