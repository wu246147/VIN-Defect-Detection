using SuperDog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Licenses
{
    public class DogClass
    {
        /// <summary>
        /// 开发商代码
        /// </summary>
        //public const string VendorCode = "s6reSnbI2Uyb6GnpGExuj+G+uiAKQmOx8x/GVORjv/iz2pbYDW71CZM8JiZdOzgXmf2LMlP" +
        //    "/qIc6bUErOTBt7+DfUUAdzbMSDTmf5YEu099A6Ah2JYppPUvJlE8J4/W9wvVNeFrGcitRll8t4VkHyThSRn2Q5WoZROMmN0" +
        //    "a8uyKLfT7oqLvvEzrHSxxRHRQXE0cP/0d7V6xZqnYGgr+KLN0DQmgpbug2SLdZCe5IHva49/3XHdMPu025qsHxqWaqUdSPM" +
        //    "n2DtGdRqodJ0xE72GgMLWw++npZ3DtH0f4kWCvUi21FOcOgeVdAv60MiTzWMBqKOFRDxBsoCCU5ExGORlxJbkhNCqtK02GQ" +
        //    "dtCXppc5rldhGBnHlwWNGw0WacO9R70UkHSsUxi33+KM73zh6lTDF5Gzk/wmrkqpFcLx8eNUFByaU6B7rftQuXs22Y77Y+A" +
        //    "wyZPC0mHd8LtqUrK4cBkruXMkUN+eUncUbLNvX/A32KqORue9rU+rnTjUwjRfvUUHZMgAyw6CpkqV9OvAmwFGYdUSSf3dOw" +
        //    "Q8Sc/HMqUEa+MGG3P7mUjmNUL7lvwolxWyD9WwkgR1gFL+iqXzeoXI80RkGH1ulTa6tT8I8aQ8Pdd6rsELAkWgllBnBLPTz" +
        //    "zQPhFSfsH2AshQnC39ZJtmZ8FrwPwKBlvCWCQ3S3Frh1MDxrAOzaYAjZX+ZqlTk03yxQ/hereXqLDwRUz9Kt2RuUbtRnfHH" +
        //    "kNCChSe3dnHMtKrP2BPsoljsIy/a6b7yAAnxDnHM4akpEQZTZ2vb6g/5GKR2+G/MR6NhW358g5uB+ZQhstuaemVsrIRhalb" +
        //    "0705y2B7WVP72BpfJSWHBDetEhcshWtB2WkM79dEDwAgi/bf6yTInhiB6hE9mkYrLWqA25U451Hv/5twKxcSD1SpHRvDHws" +
        //    "pVXCyienf6HCUVdcJOq+KLeHQ6XgWTwKipUNUaibFtNPVXgwmhdgRcGw==";//新狗NXZRD
        public const string VendorCode = "UxvL2Gj0e7ROD2qrhH0WvDsHttYh/aauJ6TifKeuPPXvbnSuVwID4b847MjwH7JTAk+S" +
            "sjrVVvNXWogSwhn4L2qbaQcvlOoHkiuhbCJw+ciXrI2AC6tatAax+/VWGdWOQnkX1uLDUDKJdtnbIqHiRawRsyP68JmfSVzP06F5" +
            "wT85hIcsvWh5sZY/lNcmPR3IoAjwiuShK7hsKXXPxNcJd2izjVWNwHNMmZRgMd9odtYhuQ9ObVOgG+Kpi/vk9EMaTEWJ4q0oikwA" +
            "OHhQU3MZx0TSpX+hlMwVL6rPL97/nQ9ehjO4FzGKN5nmHk5dZCYXnz38NC65CwhDEYxOBN1f94ROonITj8/3rpREJLFSh6pbYTtS" +
            "cLmxBn3AxgIW9znI2mH/ukEnuOr6LC0h+whXK6HfjApvn9DsSyqNLCk/6pL/E4SHhx2tFLetE2kklYRq6vFcJI8VmnBDc8ZLCa9t" +
            "L7k1TR5IFthTkQrJNtd3osKZnRN2UgUuWs3coQiUNFfiN/4mlDdoDUeit68MzLe2n0Ztt7Xa8SzYLhtNpa9ju4R6nW7oUHlNEQJG" +
            "/aQ79NmHf1XTxdbj5WSZb6+36I92SQL5ZKZGC9LdtfWuwmkXqQaqop1dBp+eWtQ/sSSbZdatOMceM2Jb8yawSczpGBK3B+rguy89" +
            "8wXP7un07yBVMWqoBzHYG7RQsMO5WFeG030SWvOMbf2eHLvbvWYtNsqaMLSDT1PcM9UNb5CBE4gLh81b/lWM4ply7D+/QsfsYZUc" +
            "wY6OuW/aa6nnxtiEgiKu1zgch26qAMQJ5wVEGFUztDMcfLHPPQIPWeEJt80MNvZKn4eU2Fn79qPotgJVgWMc38n+EKjmYAU/vJwu" +
            "0e/LW7qoIHCw+m2+enwyp//0kG60YAA2tAtm0n00YKQp+wY5NA+oavZZWQ3PBkj0RoVlEU4LWIedGpTbwNn+xGgCV1GpK6bLo52l" +
            "tdZfqffoeAxH+A==";//旧狗KNTGA

        /// <summary>
        /// 默认Scope
        /// </summary>
        public const string DefaultScope = "<dogscope />";


        static public bool LookForDog(int feature)
        {

            Dog curDog = new Dog(new DogFeature(feature));//创建绑定特征的实例

            DogStatus status = curDog.Login(VendorCode, DefaultScope);//登录
            if (status == DogStatus.StatusOk)
            {
                curDog.Logout();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取指定特征的许可状态
        /// </summary>
        /// <param name="feature"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        static public bool GetInfo(int feature, out string msg)
        {
            bool result = true;
            msg = string.Empty;

            Dog curDog = new Dog(new DogFeature(feature));//创建绑定特征的实例

            DogStatus status = curDog.Login(VendorCode, DefaultScope);//登录
            if (status != DogStatus.StatusOk)
            {
                if (status == DogStatus.InvalidVendorCode)
                {
                    msg = "Invalid vendor code.";
                }
                else if (status == DogStatus.UnknownVcode)
                {
                    msg = "Vendor Code not recognized by API.";
                }
                else
                {
                    msg = "Login to feature failed with status: " + status;
                }
                result = false;
            }

            if (result)
            {
                string info = string.Empty;
                string format =
                "<dogformat root=\"dog_info\">" +
                "    <feature>" +
                "        <attribute name=\"id\" />" +
                "        <element name=\"license\" />" +
                //"        <dog>" +
                //"          <attribute name=\"id\" />" +
                //"          <attribute name=\"type\" />" +
                //"        </dog>" +
                "    </feature>" +
                "</dogformat>";
                DogStatus read = curDog.GetSessionInfo(format, ref info);
                if (read == DogStatus.StatusOk)
                {
                    // 读取特征成功
                    XElement xElement = XElement.Parse(info).Element("feature").Element("license");
                    string type = xElement.Element("license_type").Value;
                    if (type == "perpetual")
                    {
                        // 永久激活方式
                        msg = "产品激活成功";
                    }
                    else if (type == "executions")
                    {
                        // 执行次数的验证方式
                        msg = "总激活数：" + xElement.Element("counter_fix").Value + " 当前激活次数：" + xElement.Element("counter_var").Value;
                    }
                    else if (type == "expiration")
                    {
                        // 到期时间的激活方式
                        string time_second = xElement.Element("exp_date").Value;
                        DateTime dateTime = new DateTime(1970, 1, 1).AddSeconds(double.Parse(time_second));
                        msg = "到期时间：" + dateTime.ToString("yyyy-MM-dd");
                    }
                    else if (type == "trial")
                    {
                        // 测试版
                        DateTime time_start = new DateTime(1970, 1, 1).AddSeconds(double.Parse(xElement.Element("time_start").Value));
                        DateTime time_end = time_start.AddSeconds(double.Parse(xElement.Element("total_time").Value));
                        DateTime timeNow = DateTime.Now;
                        curDog.GetTime(ref timeNow);
                        var time = time_end - timeNow;
                        msg = $"剩余激活时间：{time.Days}天{time.Hours}时{time.Minutes}分";
                    }
                    else
                    {
                        msg = "激活方式未知";
                    }
                    result = true;
                }
                else
                {
                    msg = "ReadFailed: " + read;
                    result = false;
                }
                curDog.Logout();
            }

            curDog.Dispose();

            return result;
        }

        /// <summary>
        /// 获取许可升级文本
        /// </summary>
        /// <param name="C2V">升级文本</param>
        /// <returns></returns>
        static public bool GetC2V(out string C2V)
        {
            C2V = string.Empty;
            DogStatus status = Dog.GetInfo(DefaultScope, Dog.UpdateInfo, VendorCode, ref C2V);
            if (DogStatus.StatusOk == status)
            {
                return true;
            }
            else
            {
                C2V = status.ToString() + ":" + C2V;
                return false;
            }
        }

        /// <summary>
        /// 升级许可
        /// </summary>
        /// <param name="update">升级文本</param>
        /// <param name="info">返回信息</param>
        /// <returns></returns>
        static public bool UpdateV2C(string update, out string info)
        {
            info = string.Empty;
            DogStatus status = Dog.Update(update, ref info);
            if (DogStatus.StatusOk == status)
            {
                return true;
            }
            else
            {
                info = status.ToString() + ":" + info;
                return false;
            }
        }
    }
}
