using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

public class A00DA00E
{
	internal int int_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal Process process_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal Process process_1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal ChromeDriver chromeDriver_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool A591CD23;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool C117989B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal int int_1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal Point CDA81091;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Point point_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool FCAF579A;

	internal bool C2A19D8D = false;

	internal string string_2;

	internal int int_2;

	internal string string_3 = "";

	internal string string_4 = "";

	internal string B3AB9F0D = "";

	internal string string_5 = "";

	internal string D601500A = "";

	internal string string_6 = "";

	internal string string_7 = "";

	internal string C13C829A = "";

	internal string string_8 = "";

	internal string string_9 = "";

	internal string string_10 = "";

	internal bool bool_3 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool B115A020 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_4 = false;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool bool_5 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_11;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal int int_3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string A734B20A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_12;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string EF39F7AD;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool bool_6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_7;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string E8AE019D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal double double_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Point point_1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal int int_4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_13;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal GEnum2 genum2_0;

	internal CD035E01 cd035E01_0;

	internal string string_14 = "";

	internal bool B4822192 = false;

	internal int int_5 = -1;

	internal bool bool_8 = false;

	internal int int_6 = 0;

	internal int F7140E8B = 0;

	internal int EB862F3A = 0;

	internal int int_7 = 0;

	internal string string_15 = "";

	public Process E9313927
	{
		[CompilerGenerated]
		get
		{
			return process_0;
		}
		[CompilerGenerated]
		set
		{
			process_0 = value;
		}
	}

	public Process A8213781
	{
		[CompilerGenerated]
		get
		{
			return process_1;
		}
		[CompilerGenerated]
		set
		{
			process_1 = value;
		}
	}

	public ChromeDriver EC2DDB08
	{
		[CompilerGenerated]
		get
		{
			return chromeDriver_0;
		}
		[CompilerGenerated]
		set
		{
			chromeDriver_0 = value;
		}
	}

	public bool Boolean_0
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public bool Boolean_1
	{
		[CompilerGenerated]
		get
		{
			return bool_1;
		}
		[CompilerGenerated]
		set
		{
			bool_1 = value;
		}
	}

	public bool Boolean_2
	{
		[CompilerGenerated]
		get
		{
			return bool_2;
		}
		[CompilerGenerated]
		set
		{
			bool_2 = value;
		}
	}

	public bool Boolean_3
	{
		[CompilerGenerated]
		get
		{
			return A591CD23;
		}
		[CompilerGenerated]
		set
		{
			A591CD23 = value;
		}
	}

	public bool Boolean_4
	{
		[CompilerGenerated]
		get
		{
			return C117989B;
		}
		[CompilerGenerated]
		set
		{
			C117989B = value;
		}
	}

	public string String_0
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public int Int32_0
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public string String_1
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public Point Point_0
	{
		[CompilerGenerated]
		get
		{
			return CDA81091;
		}
		[CompilerGenerated]
		set
		{
			CDA81091 = value;
		}
	}

	public Point Point_1
	{
		[CompilerGenerated]
		get
		{
			return point_0;
		}
		[CompilerGenerated]
		set
		{
			point_0 = value;
		}
	}

	public bool Boolean_5
	{
		[CompilerGenerated]
		get
		{
			return FCAF579A;
		}
		[CompilerGenerated]
		set
		{
			FCAF579A = value;
		}
	}

	public string String_2
	{
		get
		{
			return string_2;
		}
		set
		{
			string_2 = value;
		}
	}

	public int CCBDF700
	{
		get
		{
			return int_2;
		}
		set
		{
			int_2 = value;
		}
	}

	public string D21BA33B
	{
		get
		{
			return string_3;
		}
		set
		{
			string_3 = value;
		}
	}

	public string String_3
	{
		get
		{
			return string_4;
		}
		set
		{
			string_4 = value;
		}
	}

	public string String_4
	{
		get
		{
			return B3AB9F0D;
		}
		set
		{
			B3AB9F0D = value;
		}
	}

	public string String_5
	{
		get
		{
			return string_5;
		}
		set
		{
			string_5 = value;
		}
	}

	public string BBABFCAB
	{
		get
		{
			return D601500A;
		}
		set
		{
			D601500A = value;
		}
	}

	public string ECA5A53F
	{
		get
		{
			return string_6;
		}
		set
		{
			string_6 = value;
		}
	}

	public string String_6
	{
		get
		{
			return string_7;
		}
		set
		{
			string_7 = value;
		}
	}

	public string String_7
	{
		get
		{
			return C13C829A;
		}
		set
		{
			C13C829A = value;
		}
	}

	public string EE056F36
	{
		get
		{
			return string_8;
		}
		set
		{
			string_8 = value;
		}
	}

	public string String_8
	{
		get
		{
			return string_9;
		}
		set
		{
			string_9 = value;
		}
	}

	public string AD858937
	{
		get
		{
			return string_10;
		}
		set
		{
			string_10 = value;
		}
	}

	public bool Boolean_6
	{
		get
		{
			return bool_3;
		}
		set
		{
			bool_3 = value;
		}
	}

	public bool D5913FBE
	{
		[CompilerGenerated]
		get
		{
			return B115A020;
		}
		[CompilerGenerated]
		set
		{
			B115A020 = value;
		}
	}

	public bool Boolean_7
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public bool Boolean_8
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public string String_9
	{
		[CompilerGenerated]
		get
		{
			return string_11;
		}
		[CompilerGenerated]
		set
		{
			string_11 = value;
		}
	}

	public int Int32_1
	{
		[CompilerGenerated]
		get
		{
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public string A993D784
	{
		[CompilerGenerated]
		get
		{
			return A734B20A;
		}
		[CompilerGenerated]
		set
		{
			A734B20A = value;
		}
	}

	public string E63E2F0D
	{
		[CompilerGenerated]
		get
		{
			return string_12;
		}
		[CompilerGenerated]
		set
		{
			string_12 = value;
		}
	}

	public string A9294099
	{
		[CompilerGenerated]
		get
		{
			return EF39F7AD;
		}
		[CompilerGenerated]
		set
		{
			EF39F7AD = value;
		}
	}

	public bool Boolean_9
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	public bool A88E94B9
	{
		[CompilerGenerated]
		get
		{
			return bool_7;
		}
		[CompilerGenerated]
		set
		{
			bool_7 = value;
		}
	}

	public string String_10
	{
		[CompilerGenerated]
		get
		{
			return E8AE019D;
		}
		[CompilerGenerated]
		set
		{
			E8AE019D = value;
		}
	}

	public double Double_0
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public Point Point_2
	{
		[CompilerGenerated]
		get
		{
			return point_1;
		}
		[CompilerGenerated]
		set
		{
			point_1 = value;
		}
	}

	public int Int32_2
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	public string B8B6E42B
	{
		[CompilerGenerated]
		get
		{
			return string_13;
		}
		[CompilerGenerated]
		set
		{
			string_13 = value;
		}
	}

	public GEnum2 GEnum2_0
	{
		[CompilerGenerated]
		get
		{
			return genum2_0;
		}
		[CompilerGenerated]
		set
		{
			genum2_0 = value;
		}
	}

	public A00DA00E()
	{
		int_0 = 0;
		Boolean_0 = false;
		Boolean_2 = false;
		Boolean_3 = true;
		Boolean_1 = false;
		String_0 = "";
		String_1 = "";
		Point_0 = new Point(300, 300);
		Point_0 = new Point(Point_0.X, Point_0.Y);
		String_9 = "";
		Int32_1 = 0;
		Point_1 = new Point(Point_1.X, Point_1.Y);
		A993D784 = "";
		Boolean_4 = false;
		E63E2F0D = "";
		A9294099 = "data\\extension";
		Boolean_9 = false;
		Point_2 = new Point(300, 300);
		GEnum2_0 = GEnum2.const_0;
		A88E94B9 = false;
		String_10 = "";
		Double_0 = 1.0;
		Boolean_5 = true;
	}

	public (bool success, string error) method_0()
	{
		int num = 3;
		bool item;
		while (true)
		{
			if (GClass21.smethod_0("configGeneral").method_1("sizeChrome").Contains("x"))
			{
				Boolean_9 = true;
				string text = GClass21.smethod_0("configGeneral").method_1("sizeChrome").Substring(0, GClass21.smethod_0("configGeneral").method_1("sizeChrome").LastIndexOf('x'));
				int int32_ = Convert.ToInt32(GClass21.smethod_0("configGeneral").method_1("sizeChrome").Split('x')[2]);
				Point_2 = new Point(Convert.ToInt32(text.Split('x')[0]), Convert.ToInt32(text.Split('x')[1]));
				Int32_0 = int32_;
				String_0 = String_0;
			}
			E63E2F0D = GClass21.smethod_0("configGeneral").method_1("txtLinkToOtherBrowser").Trim();
			A88E94B9 = GClass21.smethod_0("configGeneral").method_5("ckbUsePortable");
			String_10 = GClass21.smethod_0("configGeneral").method_1("txtPathToPortableZip");
			if (!Boolean_0)
			{
				Boolean_0 = GClass21.smethod_0("configGeneral").method_5("ckbHideBrowser");
			}
			if (D5913FBE || Boolean_7 || Boolean_8)
			{
				Boolean_2 = false;
				if (!D5913FBE)
				{
					Boolean_0 = false;
				}
			}
			if (Boolean_0)
			{
				Boolean_2 = true;
			}
			item = false;
			try
			{
				ChromeOptions chromeOptions = new ChromeOptions();
				EB862F3A = Point_0.X;
				int_7 = Point_0.Y;
				int_6 = Point_1.X;
				F7140E8B = Point_1.Y;
				chromeOptions.AddArguments("--window-size=" + Point_0.X + "," + Point_0.Y, "--window-position=" + Point_1.X + "," + Point_1.Y);
				chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 0);
				chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.images", 0);
				if (Boolean_3)
				{
					chromeOptions.AddArgument("--mute-audio");
				}
				chromeOptions.AddArgument("--disable-blink-features=AutomationControlled");
				chromeOptions.AddAdditionalCapability("useAutomationExtension", false);
				chromeOptions.AddExcludedArgument("enable-automation");
				chromeOptions.AddUserProfilePreference("credentials_enable_service", false);
				chromeOptions.AddUserProfilePreference("profile.password_manager_enabled", false);
				if (Double_0 == 1.0)
				{
					Double_0 = (double)GClass21.smethod_0("configGeneral").method_4("nudChromeScale", 100) * 1.0 / 100.0;
				}
				if (Double_0 != 1.0)
				{
					chromeOptions.AddArgument("--force-device-scale-factor=" + Double_0);
				}
				if (E63E2F0D != "")
				{
					string text2 = E63E2F0D;
					if (!text2.EndsWith(".exe"))
					{
						text2 = (File.Exists(text2 + ".exe") ? (text2 + ".exe") : ((!File.Exists(text2 + "\\chrome.exe")) ? "" : (text2 + "\\chrome.exe")));
					}
					if (text2 != "" && File.Exists(text2))
					{
						chromeOptions.BinaryLocation = text2;
					}
				}
				if (Boolean_0)
				{
					chromeOptions.AddArgument("--headless=new");
				}
				if (Boolean_2)
				{
					chromeOptions.AddArgument("--blink-settings=imagesEnabled=false");
				}
				if (!string.IsNullOrEmpty(String_1.Trim()))
				{
					if (GClass21.smethod_0("configInteractGeneral").method_5("ckbXoaProfile"))
					{
						GClass6.DeleteFolder(String_1);
					}
					if (A88E94B9)
					{
						if (!Directory.Exists(String_1))
						{
							ZipFile.ExtractToDirectory(String_10, String_1);
						}
						chromeOptions.BinaryLocation = String_1 + "\\App\\Chrome-bin\\chrome.exe";
						chromeOptions.AddArgument("--user-data-dir=" + String_1 + "\\Data\\profile");
					}
					else
					{
						try
						{
							chromeOptions.AddArgument("--user-data-dir=" + String_1);
						}
						catch (Exception)
						{
						}
					}
				}
				if (Boolean_1)
				{
					chromeOptions.AddArguments("--incognito");
				}
				if (A9294099.Trim() != "")
				{
					if (!Directory.Exists(A9294099))
					{
						Directory.CreateDirectory(A9294099);
					}
					List<string> list = GClass6.D32638B4(A9294099);
					for (int i = 0; i < list.Count; i++)
					{
						chromeOptions.AddExtension(list[i]);
					}
				}
				if (!string.IsNullOrEmpty(A993D784.Trim()))
				{
					chromeOptions.AddArgument("--app=" + A993D784);
				}
				if (Boolean_4)
				{
					chromeOptions.AddArgument("--autoplay-policy=no-user-gesture-required");
				}
				chromeOptions.AddArguments("--disable-background-networking", "--disable-bundled-ppapi-flash", "--disable-client-side-phishing-detection", "--disable-default-apps", "--disable-hang-monitor", "--disable-prompt-on-repost", "--disable-sync", "--enable-blink-features=ShadowDOMV0", "--disable-notifications", "--no-sandbox", "--disable-gpu", "--disable-dev-shm-usage", "--disable-web-security", "--disable-rtc-smoothness-algorithm", "--disable-webrtc-hw-decoding", "--disable-webrtc-hw-encoding", "--disable-webrtc-multiple-routes", "--disable-webrtc-hw-vp8-encoding", "--enforce-webrtc-ip-permission-check", "--force-webrtc-ip-handling-policy", "--ignore-certificate-errors", "--disable-infobars", "--disable-blink-features=BlockCredentialedSubresources", "--disable-popup-blocking", "--no-default-browser-check", "--no-first-run", "--lang=en_US", "--hide-crash-restore-bubble");
				if (!string.IsNullOrEmpty(String_0) && !D5913FBE && !Boolean_7)
				{
					chromeOptions.AddArgument("--user-agent=" + String_0);
				}
				string text3 = "";
				String_9 = String_9.Trim().TrimEnd(':');
				if (!string.IsNullOrEmpty(String_9))
				{
					if (String_9.Split(':').Length == 1)
					{
						String_9 = "127.0.0.1:" + String_9;
					}
					if (GClass21.smethod_0("configGeneral").method_5("ckbUseExtensionProxy"))
					{
						chromeOptions.AddArgument("--load-extension=" + GClass23.smethod_0() + "\\extension\\Proxy");
						switch (String_9.Split(':').Length)
						{
						case 4:
							text3 = method_1(Int32_1, String_9.Split(':')[0], Convert.ToInt32(String_9.Split(':')[1]), String_9.Split(':')[2], String_9.Split(':')[3]);
							break;
						case 2:
							text3 = method_1(Int32_1, String_9.Split(':')[0], Convert.ToInt32(String_9.Split(':')[1]));
							break;
						}
					}
					else
					{
						chromeOptions.AddArgument("--proxy-server=" + ((Int32_1 == 0) ? "" : "socks5://") + String_9.Split(':')[0] + ":" + String_9.Split(':')[1]);
					}
				}
				ChromeDriverService chromeDriverService = ChromeDriverService.CreateDefaultService();
				if (!string.IsNullOrEmpty(chromeOptions.BinaryLocation))
				{
					string directoryName = Path.GetDirectoryName(chromeOptions.BinaryLocation);
					chromeDriverService = ((!File.Exists(directoryName + "\\chromedriver.exe")) ? ChromeDriverService.CreateDefaultService(GClass23.smethod_0()) : ChromeDriverService.CreateDefaultService(directoryName));
				}
				bool flag = GClass21.smethod_0("configGeneral").method_5("ckbGologin") && String_1 != "";
				bool flag2 = CD035E01.D38A6B2C();
				if (flag || flag2)
				{
					if (flag)
					{
						string path = (chromeOptions.BinaryLocation = GClass21.smethod_0("configGeneral").method_1("txtOrbitaPath"));
						chromeDriverService = ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(path));
						string text5 = String_1 + "\\Default\\Preferences";
						if (!File.Exists(text5) || !File.ReadAllText(text5).Contains("gologin"))
						{
							GClass6.smethod_77(String_1);
						}
						try
						{
							string text6 = "gologin\\" + string_3 + ".config";
							string text7 = File.ReadAllText(File.Exists(text6) ? text6 : text5);
							if (String_0 == "")
							{
								String_0 = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/113.0.0.0 Safari/537.36";
							}
							string value = Regex.Match(text7, "\"userAgent\":.*?\"(.*?)\"").Groups[1].Value;
							if (value != String_0)
							{
								text7 = text7.Replace(value, String_0);
							}
							string value2 = Regex.Match(text7, "\"proxy\":.*?\\{.*?\\},", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.CultureInvariant).Value;
							text7 = ((String_9.Split(':').Length != 4) ? text7.Replace(value2, "\"proxy\": { \"password\": \"\", \"username\": \"\" },") : text7.Replace(value2, "\"proxy\": { \"password\": \"" + String_9.Split(':')[3] + "\", \"username\": \"" + String_9.Split(':')[2] + "\" },"));
							File.WriteAllText(text5, text7);
							File.WriteAllText(text6, text7);
						}
						catch (Exception)
						{
						}
					}
					else if (flag2)
					{
						cd035E01_0 = new CD035E01(string_3);
						cd035E01_0.C0379184(String_9, String_0);
					}
				}
				else
				{
					chromeOptions.AddArgument("--disable-3d-apis");
					chromeOptions.AddArgument("--disable-webgl");
					if (String_1 != "")
					{
						GClass6.smethod_66(String_1 + "\\Default\\Preferences");
					}
					if (!GClass21.smethod_0("configGeneral").method_5("ckbUseExtensionProxy") && String_9.Split(':').Length == 4)
					{
						chromeOptions.AddExtension("extension\\proxy1.crx");
					}
				}
				List<string> list2 = new List<string>();
				if (A9294099.Trim() != "")
				{
					List<string> list3 = Directory.GetDirectories(A9294099).ToList();
					for (int j = 0; j < list3.Count; j++)
					{
						list2.Add(GClass23.smethod_0() + "\\" + list3[j]);
					}
				}
				if (list2.Count > 0)
				{
					chromeOptions.AddArgument("--load-extension=" + string.Join(",", list2));
				}
				if (flag2)
				{
					string text8 = chromeOptions.Arguments.Select((string string_0) => string_0.Trim()).Aggregate("", (string string_0, string string_1) => string_0 + " " + (string_1.Contains(" ") ? ("\"" + string_1 + "\"") : string_1));
					text8 = text8.Replace("--no-sandbox", "");
					text8 = text8.Replace("--disable-web-security", "");
					text8 = text8.Replace("--ignore-certificate-errors", "");
					text8 = text8.Replace("--disable-blink-features=BlockCredentialedSubresources", "");
					text8 = text8.Replace("--disable-blink-features=AutomationControlled", "");
					text8 = text8.Replace("--enable-blink-features=ShadowDOMV0", "");
					text8 = text8.Trim() + " ";
					if (text8.Contains("--proxy-server="))
					{
						text8 = text8.Replace(Regex.Match(text8, "--proxy-server=(.*?) ").Value, "");
					}
					if (text8.Contains("--user-data-dir="))
					{
						text8 = text8.Replace(Regex.Match(text8, "--user-data-dir=(.*?) ").Value, "");
					}
					text8 = Regex.Replace(text8, "\\s+", " ").Trim();
					cd035E01_0.method_2(text8);
					if (string.IsNullOrEmpty(cd035E01_0.C09A9F0D))
					{
						return (item, cd035E01_0.method_0());
					}
					chromeDriverService = ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(cd035E01_0.C09A9F0D), Path.GetFileName(cd035E01_0.C09A9F0D));
					chromeOptions = new ChromeOptions();
					chromeOptions.DebuggerAddress = cd035E01_0.string_3;
				}
				chromeDriverService.HideCommandPromptWindow = true;
				EC2DDB08 = new ChromeDriver(chromeDriverService, chromeOptions, TimeSpan.FromMinutes(3.0));
				A8213781 = Process.GetProcessById(chromeDriverService.ProcessId);
				EC2DDB08.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3.0);
				EC2DDB08.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60.0);
				EC2DDB08.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(60.0);
				B8B6E42B = EC2DDB08.SessionId.ToString();
				Int32_2 = chromeDriverService.Port;
				Boolean_5 = false;
				if (!Boolean_0)
				{
					method_45();
				}
				if (flag || flag2)
				{
					method_48(Point_0.X, Point_0.Y);
					B3B2DC81(Point_1.X, Point_1.Y);
					goto IL_101a;
				}
				if (GClass21.smethod_0("configGeneral").method_5("ckbUseExtensionProxy"))
				{
					for (int k = 0; k < 4; k++)
					{
						if (!method_28("textarea[id=\"proxyConfig\"]", 5.0))
						{
							F49F5326();
							item = false;
							continue;
						}
						if (text3 != "")
						{
							method_16("document.querySelector(\"#proxyConfig\").value = `" + text3 + "`;\r\ndocument.querySelector(\"#import\").click();");
						}
						break;
					}
					goto IL_101a;
				}
				if (String_9.Split(':').Length != 4)
				{
					goto IL_101a;
				}
				method_16("document.title=\"proxyauth=" + String_9 + "\"");
				int num2 = GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP");
				method_40((num2 < 3) ? 3 : num2);
				method_14("https://ifconfig.co/ip");
				if (!(method_5() == "<html><head></head><body></body></html>"))
				{
					goto IL_101a;
				}
				method_31(60);
				num--;
				if (num > 0)
				{
					continue;
				}
				return (item, "Proxy yêu cầu User/Pass!");
				IL_101a:
				item = true;
				break;
			}
			catch (Exception ex3)
			{
				if (ex3.ToString().Contains("This version of ChromeDriver only supports Chrome version"))
				{
					return (item, "Update chromedriver");
				}
				if (!ex3.ToString().Contains("ChromeDriver is assuming that Chrome has crashed"))
				{
					goto IL_1075;
				}
				num--;
				if (num <= 0)
				{
					goto IL_1075;
				}
				GClass6.smethod_82(D21BA33B);
				goto end_IL_1021;
				IL_1075:
				if (ex3.ToString().Contains("session timed out after"))
				{
					GClass6.KillProcess("chrome");
					GClass6.KillProcess("chromedriver");
				}
				method_42(ex3, "chrome.Open()");
				break;
				end_IL_1021:;
			}
		}
		return (item, "");
	}

	private string method_1(int int_8, string string_16, int int_9, string string_17 = "", string string_18 = "")
	{
		string text = "http";
		if (int_8 == 1)
		{
			text = "socks5";
		}
		return $"{{\r\n            \"scheme\": \"{text}\",\r\n            \"host\": \"{string_16}\",\r\n            \"port\": \"{int_9}\",\r\n            \"username\": \"{string_17}\",\r\n            \"password\": \"{string_18}\"\r\n        }}";
	}

	public void method_2()
	{
		if (!method_3() && !method_4())
		{
			D21DF61C.ShowWindow(E9313927.MainWindowHandle, 6);
		}
	}

	public bool method_3()
	{
		if (Boolean_5)
		{
			return true;
		}
		if (E9313927 != null && E9313927.HasExited)
		{
			Boolean_5 = true;
		}
		return Boolean_5;
	}

	public bool method_4()
	{
		return E638E032.smethod_3();
	}

	public string method_5()
	{
		if (method_3() || method_4())
		{
			return "";
		}
		try
		{
			return EC2DDB08.PageSource;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return "";
	}

	private string method_6(string string_16)
	{
		string_16 = string_16.Replace("\\", "\\\\\\\\");
		string_16 = string_16.Replace("'", "\\'");
		string_16 = string_16.Replace("\n", "\\\\n");
		return string_16;
	}

	private string method_7(bool bool_9)
	{
		return bool_9.ToString().ToLower();
	}

	private bool C93339AA(string FD83C395)
	{
		FD83C395 = method_6(FD83C395);
		string text = RunCodeChrome("IsXpath('" + FD83C395 + "')");
		return text.ToLower() == "true";
	}

	public string method_8(string string_16)
	{
		string_16 = method_6(string_16);
		return RunCodeChrome("ToJSDom('" + string_16 + "')");
	}

	public string method_9(string A7B66837, string string_16)
	{
		return method_16("return " + method_8(A7B66837) + ".getAttribute('" + string_16 + "')");
	}

	public string C1A4FA34(string string_16)
	{
		return method_16("return " + method_8(string_16) + ".value");
	}

	public string B2906888(string string_16)
	{
		return method_16("return " + method_8(string_16) + ".innerText");
	}

	public string method_10(string string_16)
	{
		return method_16("return " + method_8(string_16) + ".innerHTML");
	}

	public string method_11(string string_16)
	{
		return method_16("return " + method_8(string_16) + ".outerHTML");
	}

	public void F13AE93C(int FEBFE3B7)
	{
		method_16("window.scrollBy({ top: " + FEBFE3B7 + ",behavior: 'smooth'});");
	}

	public string EE932202()
	{
		return method_16("return navigator.userAgent");
	}

	public bool method_12(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(string_16);
			webElement.SendKeys(OpenQA.Selenium.Keys.ArrowDown);
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public string method_13()
	{
		if (method_3() || method_4())
		{
			return "";
		}
		try
		{
			return EC2DDB08.Url;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return "";
	}

	public void method_14(string string_16)
	{
		bool flag = false;
		for (int i = 0; i < 2 && !method_3() && !method_4(); i++)
		{
			try
			{
				if (i == 0)
				{
					EC2DDB08.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(5.0);
				}
				else
				{
					EC2DDB08.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60.0);
				}
				EC2DDB08.Navigate().GoToUrl(string_16);
				flag = true;
			}
			catch (Exception exception_)
			{
				method_42(exception_);
				continue;
			}
			break;
		}
		EC2DDB08.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60.0);
		if (flag && !method_3())
		{
			D881A707();
			C902C933();
		}
	}

	public void F49F5326()
	{
		try
		{
			EC2DDB08.Navigate().Refresh();
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
	}

	public void method_15(int int_8 = 1)
	{
		try
		{
			for (int i = 0; i < int_8; i++)
			{
				if (method_3())
				{
					break;
				}
				if (method_4())
				{
					break;
				}
				EC2DDB08.Navigate().Back();
				method_40(1.0);
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.GotoBackPage()");
		}
	}

	public string method_16(string string_16)
	{
		if (method_3() || method_4())
		{
			return "";
		}
		try
		{
			string text = EC2DDB08.ExecuteScript(string_16).ToString();
			return text ?? "";
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return "";
	}

	public string D817272A(double B0AA08AC, List<string> EDA3DB2A)
	{
		if (method_3() || method_4())
		{
			return "";
		}
		try
		{
			int num = 0;
			string text = "";
			text = ((!C93339AA(EDA3DB2A[0])) ? ("var arr='" + string.Join("|", EDA3DB2A) + "'.split('|');var output=0;for(i=0;i<arr.length;i++){ if (document.querySelectorAll(arr[i]).length > 0) { output = i + 1; break;}; }return (output + ''); ") : ("var arr='" + string.Join("|", EDA3DB2A) + "'.split('|');var output=0;for(i=0;i<arr.length;i++){ if (document.evaluate(arr[i], document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue != null) { output = i + 1; break;}; } return (output + '');"));
			int tickCount = Environment.TickCount;
			while (true)
			{
				num = Convert.ToInt32(method_16(text));
				if (num == 0)
				{
					if (!((double)(Environment.TickCount - tickCount) >= B0AA08AC * 1000.0))
					{
						Thread.Sleep(1000);
						continue;
					}
					break;
				}
				return EDA3DB2A[num - 1];
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return "";
	}

	public bool D70C0BB0(int int_8, string[] string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		string text = D817272A(int_8, string_16.ToList());
		if (text == "")
		{
			return false;
		}
		bool result;
		if (!(result = F51C9FAA(text)))
		{
			result = FB967934(text);
		}
		return result;
	}

	public bool DA3199A8(int E59AD183 = 0, params string[] A584CD2A)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		string text = D817272A(E59AD183, A584CD2A.ToList());
		if (text == "")
		{
			return false;
		}
		return FB967934(text);
	}

	public bool method_17(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement onElement = EC2DDB08.FindElement(By.CssSelector(string_16));
			new Actions(EC2DDB08).Click(onElement).Perform();
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool E4A9D981(string E99D3A94)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		if (!F51C9FAA(E99D3A94))
		{
			return FB967934(E99D3A94);
		}
		return true;
	}

	public IWebElement method_18(string F790B732)
	{
		if (C93339AA(F790B732))
		{
			return EC2DDB08.FindElement(By.XPath(F790B732));
		}
		string cssSelectorToFind = "";
		string text = "";
		int index = 0;
		int index2 = 0;
		string[] array = F790B732.Split('|');
		switch (array.Length)
		{
		case 1:
			cssSelectorToFind = array[0].Trim();
			break;
		case 2:
			cssSelectorToFind = array[0].Trim();
			index = Convert.ToInt32(array[1].Trim());
			break;
		case 3:
			cssSelectorToFind = array[0].Trim();
			index = Convert.ToInt32(array[1].Trim());
			text = array[2].Trim();
			break;
		case 4:
			cssSelectorToFind = array[0].Trim();
			index = Convert.ToInt32(array[1].Trim());
			text = array[2].Trim();
			index2 = Convert.ToInt32(array[3].Trim());
			break;
		}
		if (text == "")
		{
			return EC2DDB08.FindElements(By.CssSelector(cssSelectorToFind))[index];
		}
		return EC2DDB08.FindElements(By.CssSelector(cssSelectorToFind))[index].FindElements(By.CssSelector(text))[index2];
	}

	public bool F51C9FAA(string ABB090BA)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(ABB090BA);
			webElement.Click();
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_19(string FAA3C301)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			method_20(FAA3C301);
			return F51C9FAA(FAA3C301);
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_20(string ED2BB18E, int int_8 = 1)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			if (!DC108C3D(ED2BB18E))
			{
				return false;
			}
			method_40(int_8);
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool FB967934(string AA2F572D)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			EC2DDB08.ExecuteScript(method_8(AA2F572D) + ".click()");
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_21(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		method_16(method_8(string_16) + ".play()");
		return true;
	}

	public bool D4AB1315(string string_16, string F7BF148B)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			F7BF148B = GClass6.C61F4EB9(F7BF148B);
			IWebElement webElement = method_18(string_16);
			if (GClass6.smethod_80(F7BF148B))
			{
				F51C9FAA(string_16);
				F7BF148B = F7BF148B.Replace("\r\n", "*rr*nn").Replace("\n", "*rr*nn");
				F7BF148B = F7BF148B.Replace("*rr*nn", "\\r\\n").Replace("\"", "\\\"");
				method_16(method_8(string_16) + ".value=\"" + F7BF148B + "\"");
				webElement.SendKeys(" ");
			}
			else
			{
				webElement.SendKeys(F7BF148B);
				if (F7BF148B.Contains(" "))
				{
					webElement.SendKeys(" ");
				}
			}
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_22(string F627C482, string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		method_16(method_8(F627C482) + ".value = '" + string_16.Replace("'", "\\'") + "'");
		return true;
	}

	public bool A38B3714(string string_16, string string_17, bool CD882EAA = false)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		string_16 = method_6(string_16);
		string_17 = method_6(string_17);
		string text = RunCodeChrome("SendKeys2('" + string_16 + "','" + string_17 + "', " + method_7(CD882EAA) + ")");
		return text.ToLower() == "true";
	}

	public bool DF8C060A(string string_16, string string_17)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(string_16);
			webElement.SendKeys(string_17);
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_23(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(string_16);
			webElement.SendKeys(OpenQA.Selenium.Keys.Enter);
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public string FE3D0D9B(string string_16, string string_17 = "")
	{
		if (method_3() || method_4())
		{
			return "";
		}
		if (string_17 == "")
		{
			string_17 = method_13();
		}
		string newValue = method_24(string_17);
		string oldValue = method_24(string_16);
		return string_16.Replace(oldValue, newValue);
	}

	public string method_24(string string_16 = "")
	{
		if (method_3() || method_4())
		{
			return "";
		}
		if (string_16 == "")
		{
			string_16 = method_13();
		}
		return Regex.Match(string_16, "https://(.*?)facebook.com").Value;
	}

	public string DA29D8AA(string ADB84CBF, string string_16 = "https://mobile.facebook.com")
	{
		return RunCodeChrome("GetLinkFromId('" + ADB84CBF + "','" + string_16 + "')");
	}

	public bool E1A06100(string A0217006)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		A0217006 = method_6(A0217006);
		string text = RunCodeChrome("IsElementVisible('" + A0217006 + "')");
		return text == "true";
	}

	public bool method_25(string string_16, string E2804A35, double double_1, bool E92CD721 = true, double D59DE4B7 = 0.1)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			if (E92CD721)
			{
				F51C9FAA(string_16);
				method_40(D59DE4B7);
				B6806203(string_16);
			}
			switch (GClass21.smethod_0("configGeneral").method_4("tocDoGoVanBan"))
			{
			case 2:
				EC2DDB08.FindElement(By.CssSelector(string_16)).SendKeys(E2804A35);
				break;
			case 0:
			case 1:
			{
				IWebElement webElement = method_18(string_16);
				for (int i = 0; i < E2804A35.Length; i++)
				{
					webElement.SendKeys(E2804A35[i].ToString());
					if (double_1 > 0.0)
					{
						int num = Convert.ToInt32(double_1 * 1000.0);
						if (num < 100)
						{
							num = 100;
						}
						Thread.Sleep(E638E032.random_0.Next(num, num + 50));
					}
				}
				break;
			}
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_);
			return false;
		}
		return true;
	}

	public bool method_26(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(string_16);
			webElement.SendKeys(OpenQA.Selenium.Keys.Backspace);
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_27(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(string_16);
			webElement.SendKeys(OpenQA.Selenium.Keys.Control + "a");
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool B6806203(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			IWebElement webElement = method_18(string_16);
			webElement.Clear();
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool C68A3308(string string_16)
	{
		if (method_3())
		{
			return false;
		}
		method_27(string_16);
		method_26(string_16);
		return true;
	}

	public int F9AC8B01(string BEAD268C)
	{
		if (method_3() || method_4())
		{
			return 0;
		}
		int result = 0;
		try
		{
			result = ((!C93339AA(BEAD268C)) ? Convert.ToInt32(EC2DDB08.ExecuteScript("return document.querySelectorAll('" + BEAD268C.Replace("'", "\\'") + "').length+''").ToString()) : Convert.ToInt32(EC2DDB08.ExecuteScript("return document.evaluate('count(" + BEAD268C.Replace("'", "\\'") + ")', document, null, XPathResult.NUMBER_TYPE, null).numberValue").ToString()));
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return result;
	}

	public bool E081CF9A(string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		method_16(method_8(string_16) + ".remove();");
		return true;
	}

	public bool method_28(string string_16, double double_1 = 0.0)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			string text = method_8(string_16);
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!(method_16("return " + text + "!=null").ToLower() == "true"))
				{
					if (!method_3() && !method_4())
					{
						if (!((double)(Environment.TickCount - tickCount) >= double_1 * 1000.0))
						{
							method_40(1.0);
							continue;
						}
						break;
					}
					return false;
				}
				return true;
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool method_29(string string_16, double double_1 = 0.0)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		string_16 = string_16.ToLower();
		return method_28("//*[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')=\"" + string_16 + "\"]", double_1);
	}

	public bool E49C4AB9(int int_8, int int_9)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		method_16($"window.scrollTo({int_8}, {int_9})");
		return true;
	}

	public bool D38FD12D(string string_16, int FAA06688)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			string text = method_8(string_16);
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!(method_16("return " + text + "!=null").ToLower() == "false"))
				{
					if (!method_3() && !method_4())
					{
						if (Environment.TickCount - tickCount < FAA06688 * 1000)
						{
							method_40(1.0);
							continue;
						}
						break;
					}
					return false;
				}
				return true;
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public bool DC108C3D(string F68BE28A)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		method_16(method_8(F68BE28A) + ".scrollIntoView({ behavior: 'smooth', block: 'center'});");
		return true;
	}

	public bool method_30(string A11D2EA3)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		if (!E48BD423(A11D2EA3))
		{
			return DC108C3D(A11D2EA3);
		}
		return true;
	}

	public bool E48BD423(string string_16, int int_8 = 0)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		string_16 = method_6(string_16);
		string text = RunCodeChrome($"IsElementOnScreen('{string_16}',{int_8})");
		return text.ToLower() == "true";
	}

	public bool method_31(int int_8 = 5)
	{
		try
		{
			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					EC2DDB08.Quit();
				}
				catch (Exception)
				{
				}
			});
			thread.IsBackground = true;
			thread.Start();
			if (!thread.Join(int_8 * 1000))
			{
				thread.Abort();
			}
		}
		catch
		{
		}
		try
		{
			if (E9313927 != null && !E9313927.HasExited)
			{
				E9313927.Kill();
			}
			if (A8213781 != null && !A8213781.HasExited)
			{
				A8213781.Kill();
			}
		}
		catch
		{
		}
		E9313927 = null;
		A8213781 = null;
		Boolean_5 = true;
		if (!string.IsNullOrEmpty(String_1.Trim()) && GClass21.smethod_0("configInteractGeneral").method_5("ckbXoaProfile"))
		{
			for (int i = 0; i < 10; i++)
			{
				if (GClass6.DeleteFolder(String_1))
				{
					break;
				}
				GClass6.smethod_47(1.0);
			}
		}
		return true;
	}

	public bool method_32()
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			new Actions(EC2DDB08).KeyDown(OpenQA.Selenium.Keys.Shift).SendKeys(OpenQA.Selenium.Keys.ArrowUp).SendKeys(OpenQA.Selenium.Keys.ArrowUp)
				.SendKeys(OpenQA.Selenium.Keys.ArrowUp)
				.SendKeys(OpenQA.Selenium.Keys.Delete)
				.KeyUp(OpenQA.Selenium.Keys.Shift)
				.Build()
				.Perform();
		}
		catch (Exception exception_)
		{
			method_42(exception_);
			return false;
		}
		return true;
	}

	public int method_33(string A826368F, string string_16)
	{
		bool flag = false;
		if (method_3() || method_4())
		{
			return -2;
		}
		try
		{
			Screenshot screenshot = ((ITakesScreenshot)EC2DDB08).GetScreenshot();
			screenshot.SaveAsFile(A826368F + (A826368F.EndsWith("\\") ? "" : "\\") + string_16 + ".png");
			flag = true;
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.ScreenCapture(" + A826368F + "," + string_16 + ")");
		}
		return flag ? 1 : 0;
	}

	public bool B524A80C(string string_16, string string_17 = ".facebook.com")
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			string[] array = string_16.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Trim() != "")
				{
					string[] array3 = text.Split('=');
					if (array3.Count() > 1 && array3[0].Trim() != "")
					{
						OpenQA.Selenium.Cookie cookie = null;
						cookie = new OpenQA.Selenium.Cookie(array3[0].Trim(), text.Substring(text.IndexOf('=') + 1).Trim(), string_17, "/", DateTime.Now.AddDays(10.0));
						EC2DDB08.Manage().Cookies.AddCookie(cookie);
					}
				}
			}
			method_34("i_user");
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.AddCookieIntoChrome(" + string_16 + "," + string_17 + ")");
		}
		return false;
	}

	public bool method_34(string A006648A)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			EC2DDB08.Manage().Cookies.DeleteCookieNamed(A006648A);
			return true;
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
		return false;
	}

	public string method_35(string DE243401 = "facebook")
	{
		string text = "";
		try
		{
			OpenQA.Selenium.Cookie[] array = EC2DDB08.Manage().Cookies.AllCookies.ToArray();
			OpenQA.Selenium.Cookie[] array2 = array;
			foreach (OpenQA.Selenium.Cookie cookie in array2)
			{
				if (cookie.Domain.Contains(DE243401))
				{
					text = text + cookie.Name + "=" + cookie.Value + ";";
				}
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.GetCookieFromChrome(" + DE243401 + ")");
		}
		return text;
	}

	public string method_36()
	{
		return Regex.Match(method_35(), "c_user=(\\d+)").Groups[1].Value;
	}

	public string method_37()
	{
		return EC39B39B("Getfb_dtsg");
	}

	public bool method_38(string string_16 = "", bool BF845F83 = true)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			method_16("window.open('" + string_16 + "', '_blank').focus();");
			if (BF845F83)
			{
				EC2DDB08.SwitchTo().Window(EC2DDB08.WindowHandles.Last());
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_, $"chrome.OpenNewTab({string_16},{BF845F83})");
			return false;
		}
		return true;
	}

	public bool B3134DA0()
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			EC2DDB08.Close();
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.CloseCurrentTab()");
			return false;
		}
		return true;
	}

	public bool E9263D3E()
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			EC2DDB08.SwitchTo().Window(EC2DDB08.WindowHandles.First());
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.SwitchToFirstTab()");
			return false;
		}
		return true;
	}

	public bool method_39()
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			EC2DDB08.SwitchTo().Window(EC2DDB08.WindowHandles.Last());
		}
		catch (Exception exception_)
		{
			method_42(exception_, "chrome.SwitchToLastTab()");
			return false;
		}
		return true;
	}

	public void method_40(double double_1)
	{
		double_1 = Math.Floor(double_1);
		for (int i = 0; (double)i < double_1; i++)
		{
			if (method_3())
			{
				break;
			}
			if (method_4())
			{
				break;
			}
			GClass6.smethod_47(1.0);
		}
	}

	public void method_41(int B5098122, int BF3886AC)
	{
		int num = D9AD2D17(B5098122, BF3886AC);
		method_40(num);
	}

	public void method_42(Exception exception_0, string EAADAE8D = "")
	{
		try
		{
			if (exception_0 != null && (exception_0.ToString().Contains("timed out") || exception_0.ToString().Contains("disconnected") || exception_0.ToString().Contains("Unable to connect to the remote server") || exception_0.ToString().Contains("target window already closed")))
			{
				Boolean_5 = true;
			}
			if (!(EAADAE8D == "chrome.Open()"))
			{
				return;
			}
			if (!Directory.Exists("log"))
			{
				Directory.CreateDirectory("log");
			}
			if (!Directory.Exists("log\\html"))
			{
				Directory.CreateDirectory("log\\html");
			}
			if (!Directory.Exists("log\\images"))
			{
				Directory.CreateDirectory("log\\images");
			}
			Random random = new Random();
			string text = DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + random.Next(1000, 9999);
			if (EC2DDB08 != null)
			{
				string contents = method_16("var markup = document.documentElement.innerHTML;return markup;").ToString();
				method_33("log\\images\\", text);
				File.WriteAllText("log\\html\\" + text + ".html", contents);
			}
			using StreamWriter streamWriter = new StreamWriter("log\\log.txt", append: true);
			streamWriter.WriteLine("-----------------------------------------------------------------------------");
			streamWriter.WriteLine("Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
			streamWriter.WriteLine("File: " + text);
			if (EAADAE8D != "")
			{
				streamWriter.WriteLine("Error: " + EAADAE8D);
			}
			streamWriter.WriteLine();
			if (exception_0 != null)
			{
				streamWriter.WriteLine("Type: " + exception_0.GetType().FullName);
				streamWriter.WriteLine("Message: " + exception_0.Message);
				streamWriter.WriteLine("StackTrace: " + exception_0.StackTrace);
				exception_0 = exception_0.InnerException;
			}
		}
		catch
		{
		}
	}

	public bool method_43(string DA9959A5, string string_16)
	{
		if (method_3() || method_4())
		{
			return false;
		}
		try
		{
			new SelectElement(EC2DDB08.FindElement(By.CssSelector(DA9959A5))).SelectByValue(string_16);
		}
		catch (Exception exception_)
		{
			method_42(exception_);
			return false;
		}
		return true;
	}

	public void method_44()
	{
		int num = EC2DDB08.WindowHandles.Count();
		if (num > 1)
		{
			for (int i = 0; i < num - 1; i++)
			{
				E9263D3E();
				B3134DA0();
			}
			E9263D3E();
		}
	}

	public void F30895BC()
	{
		int num = EC2DDB08.WindowHandles.Count();
		if (num > 1)
		{
			for (int i = 0; i < num - 1; i++)
			{
				method_39();
				B3134DA0();
			}
			E9263D3E();
		}
	}

	private bool method_45()
	{
		try
		{
			if (E9313927 != null)
			{
				return true;
			}
			method_44();
			string string_0 = "";
			for (int i = 0; i < 10; i++)
			{
				if (method_4())
				{
					break;
				}
				try
				{
					try
					{
						string_0 = EC2DDB08.CurrentWindowHandle;
					}
					catch
					{
						string_0 = GClass6.D829FAAC(15);
					}
					if (string_0 != "")
					{
						for (int j = 0; j < 3; j++)
						{
							method_16("document.title='" + string_0 + "'");
							method_40(1.0);
							E9313927 = (from process_0 in Process.GetProcessesByName("chrome")
								where process_0.MainWindowTitle.Contains(string_0)
								select process_0).FirstOrDefault();
							if (E9313927 != null)
							{
								return true;
							}
						}
						F30895BC();
					}
				}
				catch (Exception exception_)
				{
					method_42(exception_);
				}
				method_40(1.0);
			}
		}
		catch (Exception exception_2)
		{
			method_42(exception_2);
		}
		return false;
	}

	public bool A122683C()
	{
		string text = method_13();
		if (text.Contains("checkpoint/disabled"))
		{
			return false;
		}
		string text2 = method_24(text);
		text = method_16("async function Request(){try{let a=await fetch(\"" + text2 + "/me\"),b=\"\";return a.ok&&(b=a.url),b}catch{}}var c=await Request();return c").ToString();
		if (text.Contains("checkpoint/disabled") || text.Contains("828281030927956") || text.Contains("1501092823525282"))
		{
			return false;
		}
		bool flag = false;
		List<string> list = method_16("arrAction = []; document.querySelectorAll('form[method]').forEach(e => arrAction.push(e.getAttribute('action'))); return arrAction.join('|');").ToString().Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].StartsWith("/a/home.php?") && !list[i].StartsWith("/search/?") && !list[i].StartsWith("/composer/mbasic/?"))
			{
				if (list[i].Equals("/logout.php?button_location=settings&button_name=logout") && ADBF772A.smethod_5(D21BA33B).StartsWith("1"))
				{
					flag = true;
					break;
				}
				continue;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			text2 = method_24();
			string text3 = method_46(text2 + "/home.php").ToString();
			flag = text3.Contains("href=\"/menu/bookmarks/") && text3.Contains("id=\"mbasic_logout_button\"");
		}
		return flag;
	}

	public string method_46(string string_16)
	{
		return RunCodeChrome("RequestGet('" + string_16 + "')");
	}

	public string E2081328(string BAAD7622, string AEBFB3A0)
	{
		return RunCodeChrome("RequestPost('" + BAAD7622 + "','" + AEBFB3A0 + "')");
	}

	internal int B33FF529(string string_16 = "en_US")
	{
		string text = "";
		for (int i = 0; i < 3; i++)
		{
			text = RunCodeChrome("SetFbLanguage('" + string_16 + "')");
			if (!(text == "0"))
			{
				break;
			}
		}
		return Convert.ToInt32(text);
	}

	public int D9AD2D17(int BA38C223, int F6183B37)
	{
		return E638E032.random_0.Next(BA38C223, F6183B37 + 1);
	}

	public void B3B2DC81(int int_8 = 0, int int_9 = 0)
	{
		if (!method_3() && !method_4())
		{
			try
			{
				int_6 = EC2DDB08.Manage().Window.Position.X;
				F7140E8B = EC2DDB08.Manage().Window.Position.Y;
				EC2DDB08.Manage().Window.Position = new Point(int_8, int_9);
			}
			catch (Exception exception_)
			{
				method_42(exception_);
			}
		}
	}

	public void method_47()
	{
		if (!method_3() && !method_4())
		{
			try
			{
				EC2DDB08.Manage().Window.Position = new Point(int_6, F7140E8B);
			}
			catch (Exception exception_)
			{
				method_42(exception_);
			}
		}
	}

	public void method_48(int BEA1978E = 500, int int_8 = 700)
	{
		if (BEA1978E < Point_0.X && int_8 < Point_0.Y)
		{
			return;
		}
		if (BEA1978E >= 500 && int_8 >= 700)
		{
			B4822192 = true;
		}
		if (method_3() || method_4())
		{
			return;
		}
		try
		{
			EB862F3A = EC2DDB08.Manage().Window.Size.Width;
			int_7 = EC2DDB08.Manage().Window.Size.Height;
			EC2DDB08.Manage().Window.Size = new Size(BEA1978E, int_8);
			if (C2A19D8D)
			{
				B3B2DC81(-10, -30);
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
	}

	public void method_49()
	{
		if ((EB862F3A < Point_0.X && int_7 < Point_0.Y) || method_3() || method_4())
		{
			return;
		}
		try
		{
			EC2DDB08.Manage().Window.Size = new Size(EB862F3A, int_7);
			if (C2A19D8D)
			{
				B3B2DC81(-10, -30);
			}
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
	}

	internal string method_50(string string_16)
	{
		string text = "";
		List<string> list = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
		try
		{
			int index = Convert.ToInt32(string_16.Split('|').ToList().smethod_7());
			text = list[index];
		}
		catch (Exception)
		{
			text = list.First();
		}
		return $"//*[@aria-label=\"Reactions\" and not(ancestor::*/@hidden)]//*[contains(@aria-label,\"{text}\")]";
	}

	private List<string> method_51(List<string> list_0)
	{
		List<string> BBB5BF22 = new List<string>();
		try
		{
			int int_1 = 0;
			int num = ((list_0.Count < 100) ? list_0.Count : 100);
			string E91FD11F = method_35();
			string E90F2F11 = EE932202();
			string C11A6E27 = String_9;
			int int_0 = Int32_1;
			int num2 = 0;
			while (num2 < list_0.Count)
			{
				if (int_1 < num)
				{
					Interlocked.Increment(ref int_1);
					int B1054635 = num2++;
					Thread thread = new Thread((ThreadStart)delegate
					{
						try
						{
							bool flag = false;
							string text = list_0[B1054635].Split('|')[0];
							D182BC38 d182BC = new D182BC38(E91FD11F, E90F2F11, C11A6E27, int_0);
							string text2 = d182BC.DEA5CE91("https://mbasic.facebook.com/groups/" + text + "/madminpanel");
							if (text2.Contains("/help/contact/571927962827151") || text2.Contains("madminpanel/pending/"))
							{
								flag = true;
							}
							lock (BBB5BF22)
							{
								BBB5BF22.Add(list_0[B1054635] + "|" + flag);
							}
						}
						catch
						{
						}
						Interlocked.Decrement(ref int_1);
					});
					thread.IsBackground = true;
					thread.Start();
				}
				else
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
			}
			while (int_1 > 0)
			{
				Application.DoEvents();
				Thread.Sleep(1000);
			}
		}
		catch
		{
		}
		return BBB5BF22;
	}

	public List<string> B79CE921(bool bool_9)
	{
		List<string> list = new List<string>();
		try
		{
			method_35();
			string text = method_36();
			if (!bool_9)
			{
				string input = method_46(method_24() + "/help/");
				string value = Regex.Match(input, GClass6.A9AC3093("ImR0c2dfYWciOnsidG9rZW4iOiIoLio/KSI=")).Groups[1].Value;
				if (value == "")
				{
					value = Regex.Match(input, "\"async_get_token\":\"(.*?)\"").Groups[1].Value;
				}
				if (value == "")
				{
					input = method_46("https://www.facebook.com/help");
					value = Regex.Match(input, GClass6.A9AC3093("ImR0c2dfYWciOnsidG9rZW4iOiIoLio/KSI=")).Groups[1].Value;
					if (value == "")
					{
						value = Regex.Match(input, "\"async_get_token\":\"(.*?)\"").Groups[1].Value;
					}
				}
				string string_ = "https://www.facebook.com/ajax/typeahead/first_degree.php?fb_dtsg_ag=" + value + "&filter%5B0%5D=group&viewer=" + text + "&__user=" + text + "&__a=1&__dyn=&__comet_req=0&jazoest=26581";
				input = method_46(string_).Replace("for (;;);", "");
				JObject jObject = JObject.Parse(input);
				if (jObject["redirect"] != null)
				{
					string_ = jObject["redirect"]!.ToString();
					input = method_46(string_).Replace("for (;;);", "");
					jObject = JObject.Parse(input);
				}
				foreach (JToken item in (IEnumerable<JToken>)(jObject["payload"]!["entries"]!))
				{
					try
					{
						list.Add(string.Format("{0}|{1}|{2}", item["uid"], item["text"], item["size"]));
					}
					catch
					{
					}
				}
				if (bool_9)
				{
					list = method_51(list);
				}
			}
			else
			{
				string text2 = method_76();
				string json = method_46("https://graph.facebook.com/graphql?q=nodes(" + text + "){groups{nodes{id,name,viewer_post_status,visibility,group_member_profiles{count}}}}&method=post&access_token=" + text2);
				JObject jObject2 = JObject.Parse(json);
				foreach (JToken item2 in (IEnumerable<JToken>)(jObject2[text]!["groups"]!["nodes"]!))
				{
					try
					{
						list.Add(string.Format("{0}|{1}|{2}|{3}", item2["id"], item2["name"], item2["group_member_profiles"]!["count"], (item2["viewer_post_status"]!.ToString() == "CAN_POST_WITHOUT_APPROVAL") ? "False" : "True"));
					}
					catch (Exception)
					{
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public List<string> method_52(int D60458A7 = 0)
	{
		List<string> list = new List<string>();
		try
		{
			string propertyName = method_36();
			string text = method_37();
			if (!method_13().Contains("https://www.facebook.com/api/graphql"))
			{
				method_14("https://www.facebook.com/api/graphql");
			}
			string json = method_16("async function RequestPost() { var output = ''; try { var response = await fetch('https://www.facebook.com/api/graphql', { method: 'POST', body: 'q=me(){friends}&fb_dtsg=" + text + "', headers: { 'Content-Type': 'application/x-www-form-urlencoded' } }); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestPost(); return c;");
			JObject jObject = JObject.Parse(json);
			int num = jObject[propertyName]!["friends"]!["nodes"].Count();
			for (int i = 0; i < num; i++)
			{
				if (D60458A7 != 0)
				{
					try
					{
						string text2 = jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString();
						if ((D60458A7 == 1 && GClass6.smethod_63(text2)) || (D60458A7 == 2 && !GClass6.smethod_63(text2)))
						{
							list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["id"]!.ToString());
						}
					}
					catch
					{
					}
				}
				else
				{
					list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["id"]!.ToString());
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public List<string> method_53()
	{
		List<string> list = new List<string>();
		try
		{
			string text = method_37();
			string json = E2081328("https://mobile.facebook.com/buddylist.php", "data_fetch=true&send_full_data=true&fb_dtsg=" + text + "&jazoest=&lsd=r&__dyn=&__csr=&__req=a&__a=&__user=" + string_3).Replace("for (;;);", "");
			JObject jObject = JObject.Parse(json);
			foreach (JToken item in (IEnumerable<JToken>)(jObject["payload"]!["buddylist"]!))
			{
				list.Add(item["id"]!.ToString());
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public List<string> BD8FAA19()
	{
		List<string> list = new List<string>();
		try
		{
			string text = "/messages/?folder=other";
			do
			{
				string input = method_46("https://mobile.facebook.com" + text).Replace("&amp;", "&");
				text = Regex.Match(input, "href=\"(/messages/\\?pageNum=.*?)\"").Groups[1].Value;
				MatchCollection matchCollection = Regex.Matches(input, "/messages/read/\\?tid=cid\\.c\\.(.*?)%");
				foreach (Match item in matchCollection)
				{
					list.Add(item.Groups[1].Value);
				}
			}
			while (text != "");
		}
		catch (Exception)
		{
		}
		list.Remove(string_3);
		return list;
	}

	public List<string> F084420E()
	{
		List<string> list = new List<string>();
		try
		{
			string text = "/messages/?folder=pending";
			do
			{
				string input = method_46("https://mobile.facebook.com" + text).Replace("&amp;", "&");
				text = Regex.Match(input, "href=\"(/messages/\\?pageNum=.*?)\"").Groups[1].Value;
				MatchCollection matchCollection = Regex.Matches(input, "/messages/read/\\?tid=cid\\.c\\.(.*?)%");
				foreach (Match item in matchCollection)
				{
					list.Add(item.Groups[1].Value);
				}
			}
			while (text != "");
		}
		catch (Exception)
		{
		}
		list.Remove(string_3);
		return list;
	}

	public bool C902C933()
	{
		string text = method_13();
		if (!text.Contains("601051028565049"))
		{
			return false;
		}
		string text2 = D817272A(0.0, new List<string> { "//div[@role=\"button\"][.//div/div and not(ancestor::*[@role=\"dialog\"])]", "//*[@action=\"/checkpoint/601051028565049/submit/\"]//*[@type=\"submit\"]" });
		if (text2 == "")
		{
			return false;
		}
		method_19(text2);
		method_40(2.0);
		return true;
	}

	public void method_54()
	{
		try
		{
			if (C902C933() || D881A707())
			{
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				string text = D817272A(0.0, new List<string>
				{
					"[role=\"dialog\"] [aria-label=\"[object Object]\"]", "[role=\"dialog\"] [aria-label=\"Not Now\"]", "[role=\"dialog\"] [aria-label=\"Use Page\"]", "[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]", "[aria-label=\"Done\"]", "[aria-label=\"Xong\"]", "[data-visualcompletion=\"ignore\"] [role=\"dialog\"] [role=\"button\"]", "[style=\"transform: translateX(0%) translateZ(1px);\"]>div>div:nth-child(2)>div:nth-child(3)>div", "[style=\"transform: translate(16px, 0px);\"] [role=\"button\"]", "[style=\"padding-top: 40px;\"]>div>div>[role=\"button\"]",
					"[style=\"transform: translateX(0%) translateZ(1px);\"] [role=\"button\"]", "[role=\"dialog\"]>div>div>div:nth-child(3)>div", "[role=\"dialog\"] [style*=\"transform: translate\"]>div>div>div [role=\"button\"]", "[data-testid=\"cookie-policy-manage-dialog\"] > [role=\"dialog\"] [aria-label]:not([aria-disabled=\"true\"])"
				});
				string text2 = text;
				string text3 = text2;
				switch (Class145.AE114F16(text3))
				{
				default:
					return;
				case 716036627u:
					if (!(text3 == "[style=\"transform: translateX(0%) translateZ(1px);\"] [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 615184787u:
					if (!(text3 == "[role=\"dialog\"]>div>div>div:nth-child(3)>div"))
					{
						return;
					}
					goto IL_0350;
				case 458653063u:
					if (!(text3 == "[style=\"transform: translateX(0%) translateZ(1px);\"]>div>div:nth-child(2)>div:nth-child(3)>div"))
					{
						return;
					}
					goto IL_0350;
				case 1692541720u:
					if (!(text3 == "[aria-label=\"Xong\"]"))
					{
						return;
					}
					goto IL_0350;
				case 737127231u:
					if (!(text3 == "[style=\"transform: translate(16px, 0px);\"] [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 2528427641u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]"))
					{
						return;
					}
					goto IL_0350;
				case 1817943238u:
					if (text3 == "[data-testid=\"cookie-policy-manage-dialog\"] > [role=\"dialog\"] [aria-label]:not([aria-disabled=\"true\"])")
					{
						method_19(text + "|" + (F9AC8B01(text) - 1));
						break;
					}
					return;
				case 2721477684u:
					if (!(text3 == "[role=\"dialog\"] [style*=\"transform: translate\"]>div>div>div [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 2690410623u:
					if (!(text3 == "[data-visualcompletion=\"ignore\"] [role=\"dialog\"] [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 2615523657u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"[object Object]\"]"))
					{
						return;
					}
					if (method_28("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]"))
					{
						FB967934("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]");
						break;
					}
					if (method_28("(//*[@role=\"dialog\"]//*[@role=\"radio\"])[last()]"))
					{
						FB967934("(//*[@role=\"dialog\"]//*[@role=\"radio\"])[last()]");
					}
					FB967934("(//*[@role=\"dialog\"]//*[@aria-label=\"[object Object]\"])[last()]");
					break;
				case 3408643542u:
					if (!(text3 == "[style=\"padding-top: 40px;\"]>div>div>[role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 3199891620u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"Not Now\"]"))
					{
						return;
					}
					goto IL_0350;
				case 4207376459u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"Use Page\"]"))
					{
						return;
					}
					goto IL_0350;
				case 3896031394u:
					{
						if (!(text3 == "[aria-label=\"Done\"]"))
						{
							return;
						}
						goto IL_0350;
					}
					IL_0350:
					if (E1A06100(text))
					{
						string text4 = method_13();
						if (!text4.Contains("facebook.com/messages/") && !text4.Contains("&rdid=") && !text4.Contains("/posts/") && !text4.Contains("?story_fbid="))
						{
							DC108C3D(text);
							method_40(1.0);
							FB967934(text);
							break;
						}
						return;
					}
					return;
				}
				method_40(1.0);
			}
		}
		catch
		{
		}
	}

	public int C3250D05(string string_16 = "")
	{
		if (string_16 == "")
		{
			string_16 = method_13();
		}
		return ADBF772A.A89AF136(string_16);
	}

	internal void method_55()
	{
		if (C902C933() || (method_28("[href=\"/\"]") && !method_13().Contains("facebook.com/privacy/consent_framework/prompt/")))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (C3250D05() == 1)
			{
				for (int j = 0; j < 10; j++)
				{
					if (!method_13().Contains(".facebook.com/privacy/consent/"))
					{
						break;
					}
					F13711BD();
					method_40(2.0);
				}
				if (method_28("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label][role=\"button\"]:has(svg)") && FB967934("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label][role=\"button\"]:has(svg)"))
				{
					method_40(2.0);
				}
				if (method_13().Contains("facebook.com/checkpoint/block") && method_28("[href*=\"facebook.com/communitystandards\"]") && F51C9FAA("#checkpointBottomBar button, #checkpointSubmitButton button"))
				{
					continue;
				}
				break;
			}
			if (method_28("[data-cookiebanner=\"accept_button\"]"))
			{
				method_16("document.querySelector('[data-cookiebanner=\"accept_button\"]').click()");
				continue;
			}
			if (method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
			{
				F51C9FAA("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
				continue;
			}
			string text = method_13();
			if (text.Contains("facebook.com/si/actor_experience/actor_gateway"))
			{
				string text2 = D817272A(10.0, new List<string> { "[data-nt=\"NT:IMAGE\"]", "button[data-sigil=\"touchable\"]" });
				if (text2 == "[data-nt=\"NT:IMAGE\"]")
				{
					num++;
					if (num <= 1)
					{
						FB967934(text2);
						method_40(2.0);
						continue;
					}
					break;
				}
				if (text2 == "button[data-sigil=\"touchable\"]")
				{
					F51C9FAA(text2);
					method_40(2.0);
					break;
				}
			}
			if (text.Contains("facebook.com/legal_consent"))
			{
				FB967934("button[type=\"submit\"]");
				method_40(1.0);
				FB967934("button[type=\"submit\"]:last-child");
				method_40(1.0);
				FB967934("button[type=\"submit\"]");
				method_40(1.0);
				FB967934("#consent-page-container button[type=\"submit\"]:last-child");
				method_40(1.0);
				continue;
			}
			if (!text.Contains("facebook.com/privacy/consent_framework/prompt/"))
			{
				break;
			}
			if (method_28("[href=\"/\"]"))
			{
				method_14("https://www.facebook.com/");
				continue;
			}
			if (method_28("[type=\"checkbox\"][name=\"personal_data_toggle\"]"))
			{
				method_16("document.querySelector('[type=\"checkbox\"][name=\"personal_data_toggle\"]').checked=true;");
			}
			if (method_28("[type=\"checkbox\"][name=\"data_shared_3pd_toggle\"]"))
			{
				method_16("document.querySelector('[type=\"checkbox\"][name=\"data_shared_3pd_toggle\"]').checked=true;");
			}
			if (method_28("[type=\"checkbox\"][name=\"cross_border_data_transfer_toggle\"]"))
			{
				method_16("document.querySelector('[type=\"checkbox\"][name=\"cross_border_data_transfer_toggle\"]').checked=true;");
			}
			if (method_28("[type=\"checkbox\"][name=\"location_info_toggle\"]"))
			{
				method_16("document.querySelector('[type=\"checkbox\"][name=\"location_info_toggle\"]').checked=true;");
			}
			FB967934("button[name=\"primary_consent_button\"]");
			method_40(2.0);
		}
	}

	public void method_56(string E6B5A304 = "")
	{
		if (E6B5A304 == "")
		{
			E6B5A304 = method_13();
		}
		string_15 = E6B5A304;
	}

	public bool C497E611(int int_8, string string_16 = "")
	{
		int tickCount = Environment.TickCount;
		while (!method_3() && !method_4())
		{
			if (string_16 == "")
			{
				string_16 = method_13();
			}
			if (!(string_15 != string_16))
			{
				if (int_8 == 0)
				{
					break;
				}
				method_40(1.0);
				string_16 = "";
				if (Environment.TickCount - tickCount >= int_8 * 1000)
				{
					break;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	public bool E899EB84(Func<bool> func_0, int int_8)
	{
		int tickCount = Environment.TickCount;
		while (!method_3() && !method_4())
		{
			if (!func_0())
			{
				if (int_8 == 0)
				{
					break;
				}
				method_40(1.0);
				if (Environment.TickCount - tickCount >= int_8 * 1000)
				{
					break;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	internal void CEAB710B()
	{
		string text = "300645083384735";
		method_14("https://mobile.facebook.com/privacy/touch/composer/selector/?logging_source=composer_options&paipv=0");
		if (method_16("return document.querySelector('[href^=\"/privacy/save/\"] [name=\"privacyx\"][value=\"" + text + "\"]').checked").ToString().ToLower() != "true")
		{
			string text2 = method_16("return document.querySelector('[href^=\"/privacy/save/?privacy_x=" + text + "\"]').getAttribute('href')").ToString();
			if (text2 != "")
			{
				string text3 = method_24(method_13());
				text2 = text3 + text2;
				method_14(text2);
			}
			else if (method_28("#modalDialogView [type=\"submit\"]", 5.0))
			{
				FB967934("#modalDialog [data-sigil=\"audience-options-list\"] input[type=\"radio\"]");
				method_40(2.0);
				FB967934("#modalDialogView [type=\"submit\"]");
				method_40(2.0);
			}
		}
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RunScript(byte[] FD2A5691, byte[] byte_0, byte[] byte_1, byte[] byte_2, byte[] byte_3);

	public string EC39B39B(string FC919D19, string string_16 = "")
	{
		if (method_3() || method_4())
		{
			return "";
		}
		string a73158A = "";
		if (GClass21.smethod_0("configDebug").method_5("ckbUseScriptFile"))
		{
			a73158A = GClass21.smethod_0("configDebug").method_1("txtFilePath");
		}
		string text = GClass6.ParseData(RunScript(GClass6.C2Go(Int32_2.ToString()), GClass6.C2Go(B8B6E42B), GClass6.C2Go(a73158A), GClass6.C2Go(FC919D19), GClass6.C2Go(string_16)));
		try
		{
			JObject jObject = JObject.Parse(text);
			if (Convert.ToBoolean(jObject["closed"]))
			{
				Boolean_5 = true;
			}
			text = jObject["result"]!.ToString();
			if (text == "")
			{
				text = jObject["error"]!.ToString();
			}
		}
		catch (Exception)
		{
		}
		return text;
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RunCode(byte[] byte_0, byte[] byte_1, byte[] byte_2);

	public string RunCodeChrome(string string_16)
	{
		IntPtr intptr_ = IntPtr.Zero;
		if (method_3() || method_4())
		{
			return "";
		}
        string json = GClass6.ParseData(RunCode(GClass6.C2Go(Int32_2.ToString()), GClass6.C2Go(B8B6E42B), GClass6.C2Go(string_16)));
        try
		{		
			JObject jObject = JObject.Parse(json);
			if (Convert.ToBoolean(jObject["closed"]))
			{
				Boolean_5 = true;
			}
			json = jObject["result"]!.ToString();
			if (json == "")
			{
				json = jObject["error"]!.ToString();
			}
		}
		catch (Exception)
		{
		}
        return json;
    }

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr StopCode(byte[] BEB1FF26, byte[] byte_0);

	public string method_58()
	{
		return GClass6.ParseData(StopCode(GClass6.C2Go(Int32_2.ToString()), GClass6.C2Go(B8B6E42B)));
	}

	public void method_59(int F5300E9E = 2)
	{
		List<string> list = new List<string>();
		switch (F5300E9E)
		{
		case 1:
			list = new List<string> { "https://facebook.com", "https://www.facebook.com", "https://web.facebook.com" };
			break;
		case 2:
			list = new List<string> { "https://mobile.facebook.com", "https://m.facebook.com" };
			break;
		case 3:
			list = new List<string> { "https://mbasic.facebook.com", "https://d.facebook.com" };
			break;
		}
		foreach (string item in list)
		{
			string text = method_13();
			if (C3250D05(text) != F5300E9E)
			{
				string value = Regex.Match(text, "https://(.*?)facebook.com").Value;
				text = ((value == "") ? item : text.Replace(value, item));
				if (text.Contains("?") && !text.Contains("?id=") && !text.Contains("?story_fbid") && !text.Contains("recover/password") && !text.Contains("?fbid=") && !text.Contains("?v=") && !text.Contains("/si/actor_experience/actor_gateway/nt/?flow_id=") && !text.Contains("1501092823525282"))
				{
					text = text.Split('?')[0].TrimEnd('/');
				}
				method_14(text);
				method_40(2.0);
				continue;
			}
			break;
		}
	}

	internal List<string> method_60(bool E6A8FD8C = false)
	{
		List<string> list = new List<string>();
		string json = RunCodeChrome("GetContact()");
		try
		{
			JArray jArray = JArray.Parse(json);
			foreach (JToken item in jArray)
			{
				if (!(item["type"]!.ToString() != "phone") && (!E6A8FD8C || !Convert.ToBoolean(item["pending"])))
				{
					list.Add(item["contact"]!.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	internal List<string> F109DFB5()
	{
		if (!method_13().StartsWith("https://www.facebook.com"))
		{
			method_14("https://www.facebook.com/api/graphql/");
		}
		string string_ = GClass6.B228A69A("GetEmail");
		string text = method_16(string_).ToString();
		return text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	internal List<string> method_61(bool D1287937 = false)
	{
		List<string> list = new List<string>();
		string json = RunCodeChrome("GetContact()");
		try
		{
			JArray jArray = JArray.Parse(json);
			foreach (JToken item in jArray)
			{
				if (!(item["type"]!.ToString() != "email") && (!D1287937 || !Convert.ToBoolean(item["pending"])))
				{
					list.Add(item["contact"]!.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	internal string method_62(string string_16)
	{
		if (!method_13().StartsWith("https://www.facebook.com"))
		{
			method_14("https://www.facebook.com/api/graphql/");
		}
		string string_17 = GClass6.B228A69A("CheckGroup").Replace("{fb_dtsg}", string_16);
		return method_16(string_17).ToString();
	}

	internal string D7ABCF30(string A1A2082E)
	{
		if (!method_13().StartsWith("https://graph.facebook.com/"))
		{
			method_14("https://graph.facebook.com/");
		}
		string string_ = GClass6.B228A69A("CheckGroup2").Replace("{token}", A1A2082E);
		return method_16(string_).ToString();
	}

	internal string AE21A89E(string string_16)
	{
		if (!method_13().StartsWith("https://graph.facebook.com/"))
		{
			method_14("https://graph.facebook.com/");
		}
		string string_17 = GClass6.B228A69A("CheckBM").Replace("{token}", string_16);
		return method_16(string_17).ToString();
	}

	internal string method_63(string string_16)
	{
		if (!method_13().StartsWith("https://graph.facebook.com/"))
		{
			method_14("https://graph.facebook.com/");
		}
		string string_17 = GClass6.B228A69A("CheckNgayTao_Friend").Replace("{token}", string_16);
		return method_16(string_17).ToString();
	}

	internal string method_64(string string_16, string string_17, string E42D7CA4, string C49E950F)
	{
		if (!method_13().StartsWith("https://graph.facebook.com/"))
		{
			method_14("https://graph.facebook.com/");
		}
		string string_18 = GClass6.B228A69A("Check_friend_page_ads").Replace("{token}", string_16).Replace("{friend}", string_17)
			.Replace("{page}", E42D7CA4)
			.Replace("{ads}", C49E950F);
		return method_16(string_18).ToString();
	}

	internal string method_65()
	{
		if (!method_13().StartsWith("https://www.facebook.com"))
		{
			method_14("https://www.facebook.com/api/graphql/");
		}
		string string_ = GClass6.B228A69A("CheckDating");
		return method_16(string_).ToString();
	}

	internal void EE800137(List<string> list_0)
	{
		if (!method_13().StartsWith("https://www.facebook.com") || method_13().Contains("https://www.facebook.com/api/graphql"))
		{
			method_14("https://www.facebook.com/");
		}
		string text = GClass6.B228A69A("DeletePhone");
		foreach (string item in list_0)
		{
			if (method_16(text.Replace("{phone}", item)).ToString().Contains("Confirmation Required"))
			{
				break;
			}
		}
	}

	public string method_66()
	{
		string result = "";
		try
		{
			if (!method_13().StartsWith("https://www.facebook.com") || method_13().Contains("https://www.facebook.com/api/graphql"))
			{
				method_14("https://www.facebook.com/");
			}
			string string_ = GClass6.B228A69A("CheckLocation");
			result = method_16(string_).ToString();
		}
		catch
		{
		}
		return result;
	}

	public string E93646A3()
	{
		string result = "";
		try
		{
			if (!method_13().StartsWith("https://www.facebook.com"))
			{
				method_14("https://www.facebook.com/api/graphql");
			}
			string string_ = GClass6.B228A69A("CheckPrimaryLocation");
			result = method_16(string_).ToString();
		}
		catch
		{
		}
		return result;
	}

	internal void D72E7A2D(List<string> list_0)
	{
		if (!method_13().StartsWith("https://accountscenter.facebook.com/"))
		{
			method_14("https://accountscenter.facebook.com/");
		}
		string text = GClass6.B228A69A("DeletePhone2");
		foreach (string item in list_0)
		{
			method_16(text.Replace("{phone}", item)).ToString();
		}
	}

	internal bool method_67(string C89E5DBD)
	{
		C89E5DBD = C89E5DBD.ToLower();
		string string_ = "[{\"name\":\"email\", \"value\":\"" + C89E5DBD + "\", \"type\":\"text\"}]";
		string json = EC39B39B("AddEmail", string_);
		try
		{
			JObject jObject = JObject.Parse(json);
			return Convert.ToBoolean(jObject["success"]);
		}
		catch
		{
		}
		return false;
	}

	internal bool C49E6610(string string_16)
	{
		string_16 = string_16.ToLower();
		string string_17 = "[{\"name\":\"email\", \"value\":\"" + string_16 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("AddEmail2", string_17);
		try
		{
			JObject jObject = JObject.Parse(json);
			return Convert.ToBoolean(jObject["success"]);
		}
		catch
		{
		}
		return false;
	}

	internal bool method_68(string B610F4B6)
	{
		B610F4B6 = B610F4B6.ToLower();
		List<string> list = method_61();
		list.Remove(B610F4B6);
		if (list.Count == 0)
		{
			return true;
		}
		string text = RunCodeChrome("ReauthPassword('" + String_3 + "')");
		if (text != "true")
		{
			return false;
		}
		foreach (string item in list)
		{
			RunCodeChrome("DeleteEmail2('" + String_3 + "','" + item + "')");
		}
		list = method_61();
		list.Remove(B610F4B6);
		return list.Count == 0;
	}

	internal void BC20F41B(List<string> list_0)
	{
		string text = GClass6.B228A69A("DeleteMail2");
		if (!method_13().StartsWith("https://accountscenter.facebook.com/"))
		{
			method_14("https://accountscenter.facebook.com/");
		}
		foreach (string item in list_0)
		{
			method_16(text.Replace("{email}", item)).ToString();
		}
	}

	internal void DD9DBF20(bool bool_9, bool bool_10)
	{
		string text = "";
		string string_ = GClass6.B228A69A("CheckSessionFb");
		if (!method_13().StartsWith("https://www.facebook.com") || method_13().Contains("https://www.facebook.com/api/graphql"))
		{
			method_14("https://www.facebook.com/");
		}
		text = method_16(string_).ToString();
		string_ = GClass6.B228A69A("LogoutOldDevice");
		try
		{
			string text2 = "";
			JObject jObject = JObject.Parse(text);
			JToken jToken = jObject["data"]!["security_settings"]!["sessions"]!["edges"];
			foreach (JToken item in (IEnumerable<JToken>)jToken)
			{
				try
				{
					bool flag = Convert.ToBoolean(item["node"]!["is_active"]!.ToString());
					string text3 = item["node"]!["sid"]!.ToString();
					if (text3 != "")
					{
						if (flag && bool_10)
						{
							text2 = text3;
						}
						if (!flag && bool_9)
						{
							text = method_16(string_.Replace("{sid}", text3)).ToString();
						}
					}
				}
				catch
				{
				}
			}
			if (text2 != "")
			{
				text = method_16(string_.Replace("{sid}", text2)).ToString();
			}
		}
		catch
		{
		}
	}

	public bool method_69(string CE34301D, string string_16)
	{
		bool result = false;
		try
		{
			D182BC38 d182BC = new D182BC38(CE34301D);
			string input = d182BC.DEA5CE91("https://www.facebook.com/profile.php?id=" + string_16);
			string value = Regex.Match(input, "\"profile_admin_invite_id\":\"(\\d+)").Groups[1].Value;
			string value2 = Regex.Match(input, "DTSGInitData\",\\[\\],{\"token\":\"(.*?)\"").Groups[1].Value;
			string value3 = Regex.Match(input, "LSD\",\\[\\],{\"token\":\"(.*?)\"").Groups[1].Value;
			if (value != "")
			{
				string value4 = Regex.Match(CE34301D, "c_user=(\\d+)").Groups[1].Value;
				string text = "https://www.facebook.com/api/graphql/";
				string text2 = "av=" + value4 + "&__user=" + value4 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + value2 + "&jazoest=22037&lsd=" + value3 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&fb_api_req_friendly_name=ProfilePlusCometAcceptOrDeclineAdminInviteMutation&variables=%7B%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + value4 + "%22%2C%22is_accept%22%3Atrue%2C%22profile_admin_invite_id%22%3A%22" + value + "%22%2C%22user_id%22%3A%22" + string_16 + "%22%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=6438160746194698";
				input = d182BC.method_0(text, text2);
				result = input.Contains("accept_or_decline_profile_plus_admin_invite") && !input.Contains("\"errors\"");
				return result;
			}
			return result;
		}
		catch (Exception)
		{
			return result;
		}
	}

	internal string method_70(string string_16, string string_17)
	{
		string text = "";
		string_16 = string_16.smethod_1();
		if (string_16 == "")
		{
			string text2 = (from F5A9B505 in Class21.smethod_2()
				orderby Guid.NewGuid()
				select F5A9B505).First();
			string text3 = (from string_0 in Class21.smethod_3()
				orderby Guid.NewGuid()
				select string_0).First().Trim();
			string text4 = (from string_0 in Class21.smethod_4()
				orderby Guid.NewGuid()
				select string_0).First();
			string_16 = text2 + ((text3 == "") ? " " : (" " + text3 + " ")) + text4;
		}
		if (string_17 == "")
		{
			string_17 = GClass6.smethod_87(1, "a_A");
		}
		if (GClass6.A634CC94(string_17))
		{
			if (!method_13().StartsWith("https://www.facebook.com") || method_13().Contains("https://www.facebook.com/api/graphql"))
			{
				method_14("https://www.facebook.com/");
			}
			string string_18 = GClass6.B228A69A("CreatePagePro5").Replace("{pageName}", string_16).Replace("{catagoryId}", string_17);
			text = method_16(string_18).ToString();
		}
		else
		{
			string text5 = "[aria-label^=\"Category\"] input";
			string text6 = "[role=\"listbox\"] [role=\"option\"]";
			string aBB090BA = "[aria-label=\"Create Page\"]";
			string string_19 = "[aria-label=\"Create Page\"] [role=\"progressbar\"], [aria-label=\"Create Page\"] [data-visualcompletion=\"loading-state\"]";
			B33FF529();
			method_48();
			while (true)
			{
				method_14("https://www.facebook.com/pages/?category=your_pages&ref=bookmarks");
				method_40(2.0);
				int num = method_122();
				if (num == 1)
				{
					continue;
				}
				if (new List<int> { -3, -2, -1, 2 }.Contains(num))
				{
					break;
				}
				List<string> second = E00AC1A2();
				if (!method_13().StartsWith("https://www.facebook.com"))
				{
					method_14("https://www.facebook.com/pages/?category=your_pages&ref=bookmarks");
					method_40(2.0);
					D881A707();
				}
				int tickCount = Environment.TickCount;
				int num2 = 60;
				while (true)
				{
					string text7 = D817272A(0.0, new List<string> { "[aria-label^=\"Page name\"] input", "[href^=\"/pages/creation/\"],[aria-label^=\"Create new \" i]" });
					string text8 = text7;
					string text9 = text8;
					if (text9 == "[href^=\"/pages/creation/\"],[aria-label^=\"Create new \" i]")
					{
						if (method_28("[href^=\"/pages/creation/?profile_switcher_unified_creation\"]"))
						{
							F51C9FAA("[href^=\"/pages/creation/?profile_switcher_unified_creation\"]");
						}
						else if (method_28("//*[text()=\"Public Page\"]"))
						{
							F51C9FAA("//*[text()=\"Public Page\"]");
							method_40(1.0);
							method_19("[aria-label=\"Next\"]");
						}
						else
						{
							F51C9FAA(text7);
						}
					}
					else if (!(text9 == "[aria-label^=\"Page name\"] input"))
					{
						method_54();
						num = method_122();
						if (num == 1)
						{
							break;
						}
						if (new List<int> { -3, -2, -1, 2 }.Contains(num))
						{
							goto end_IL_0413;
						}
					}
					else
					{
						F51C9FAA(text7);
						method_27(text7);
						D4AB1315(text7, string_16);
						method_40(2.0);
						F51C9FAA(text5);
						D4AB1315(text5, string_17);
						method_40(2.0);
						if (!method_28(text6, 10.0))
						{
							method_32();
						}
						else
						{
							F51C9FAA(text6);
							method_40(2.0);
							F51C9FAA(aBB090BA);
							method_40(2.0);
							if (D38FD12D(string_19, 60))
							{
								text = E00AC1A2().Except(second).FirstOrDefault();
								if (!string.IsNullOrEmpty(text))
								{
									F49F5326();
									D881A707(10);
								}
								goto end_IL_0413;
							}
						}
					}
					if (Environment.TickCount - tickCount > num2 * 1000)
					{
						goto end_IL_0413;
					}
					method_40(2.0);
				}
				continue;
				end_IL_0413:
				break;
			}
			method_49();
		}
		return text;
	}

	public bool D881A707(int AABC30A5 = 0)
	{
		try
		{
			if (AABC30A5 > 0)
			{
				WebDriverWait webDriverWait = new WebDriverWait(EC2DDB08, TimeSpan.FromSeconds(AABC30A5));
				webDriverWait.Until(ExpectedConditions.AlertIsPresent());
			}
			EC2DDB08.SwitchTo().Alert().Accept();
			return true;
		}
		catch
		{
		}
		return false;
	}

	internal bool method_71(string string_16, string BC374D9F)
	{
		if (!method_13().StartsWith("https://www.facebook.com") || method_13().Contains("https://www.facebook.com/api/graphql"))
		{
			method_14("https://www.facebook.com/");
		}
		method_74(string_16);
		method_14("https://www.facebook.com/settings/?tab=profile_access");
		string string_17 = "[{\"name\":\"pageId\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"toUid\", \"value\":\"" + BC374D9F + "\", \"type\":\"text\"},{\"name\":\"pass\", \"value\":\"" + String_3 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("ShareAdminPagePro5", string_17);
		JObject jObject = JObject.Parse(json);
		bool result = Convert.ToBoolean(jObject["success"]);
		method_74("");
		return result;
	}

	public string method_72()
	{
		return Regex.Match(method_35(), "i_user=(\\d+)").Groups[1].Value;
	}

	internal bool method_73(string A6A22B31, string string_16)
	{
		if (!method_13().StartsWith("https://www.facebook.com") || method_13().Contains("https://www.facebook.com/api/graphql"))
		{
			method_14("https://www.facebook.com/");
		}
		if (method_72() != A6A22B31)
		{
			method_74(A6A22B31);
			method_14("https://www.facebook.com/settings/?tab=profile_access");
		}
		string string_17 = "[{\"name\":\"pageId\", \"value\":\"" + A6A22B31 + "\", \"type\":\"text\"},{\"name\":\"toUid\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"pass\", \"value\":\"" + String_3 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("RemoveAdminPagePro5", string_17);
		JObject jObject = JObject.Parse(json);
		bool result = Convert.ToBoolean(jObject["success"]);
		method_74("");
		return result;
	}

	public List<string> E00AC1A2()
	{
		List<string> list = new List<string>();
		if (!method_13().StartsWith("https://www.facebook.com"))
		{
			method_14("https://www.facebook.com/api/graphql");
		}
		string string_ = GClass6.B228A69A("GetPagePro5");
		string text = method_16(string_).ToString();
		return text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	public void method_74(string CC0CDA94)
	{
		try
		{
			OpenQA.Selenium.Cookie cookie = new OpenQA.Selenium.Cookie("i_user", CC0CDA94, ".facebook.com", "/", DateTime.Now.AddDays(10.0));
			EC2DDB08.Manage().Cookies.AddCookie(cookie);
			F49F5326();
		}
		catch (Exception exception_)
		{
			method_42(exception_);
		}
	}

	public void method_75()
	{
		if (C3250D05() != 1)
		{
			method_14("https://www.facebook.com/");
		}
		try
		{
			string string_ = GClass6.B228A69A("IncomingCallSounds");
			method_16(string_).ToString();
			string_ = GClass6.B228A69A("MessageSounds");
			method_16(string_).ToString();
			string_ = GClass6.B228A69A("PopupNewMessages");
			method_16(string_).ToString();
			string_ = GClass6.B228A69A("ShowContacts");
			method_16(string_).ToString();
		}
		catch (Exception)
		{
		}
	}

	public string method_76()
	{
		string text = EC39B39B("GetTokenEAABs");
		if (!text.StartsWith("EAA"))
		{
			text = "";
		}
		return text;
	}

	public string D0A80490()
	{
		string text = EC39B39B("GetTokenEAAAAU");
		if (text.StartsWith("EAA"))
		{
			return text;
		}
		int num = 0;
		while (true)
		{
			if (num < 3)
			{
				text = GClass6.F402CBA6(D21BA33B, String_3, String_4, String_9, Int32_1).Split('|')[0];
				if (text.StartsWith("EAA"))
				{
					break;
				}
				num++;
				continue;
			}
			return "";
		}
		return text;
	}

	public string C1037035()
	{
		string text = "";
		if (!text.StartsWith("EAA"))
		{
			for (int i = 0; i < 3; i++)
			{
				string text2 = String_4;
				string string_ = "[{\"name\":\"fa2\", \"value\":\"" + text2 + "\", \"type\":\"text\"}]";
				text = EC39B39B("GetTokenEAAG", string_);
				if (text.StartsWith("EAA"))
				{
					break;
				}
				C902C933();
				method_40(3.0);
			}
		}
		return text;
	}

	public string AB2C9839()
	{
		string text = EC39B39B("GetTokenEAAAAY");
		if (text.StartsWith("EAA"))
		{
			return text;
		}
		text = GClass6.smethod_5(D21BA33B, String_3, String_4, String_9, Int32_1).Split('|')[0];
		if (text.StartsWith("EAA"))
		{
			return text;
		}
		return "";
	}

	public string method_77()
	{
		string text = EC39B39B("GetTokenEAABw");
		if (!text.StartsWith("EAA"))
		{
			text = "";
		}
		return text;
	}

	public string method_78(string E22B863E, int int_8)
	{
		try
		{
			string string_ = $"[{{\"name\":\"tuKhoa\", \"value\":\"{E22B863E}\", \"type\":\"text\"}}, {{\"name\":\"limit\", \"value\":\"{int_8}\", \"type\":\"number\"}}]";
			return EC39B39B("SearchGroup", string_);
		}
		catch (Exception)
		{
		}
		return "";
	}

	public bool method_79()
	{
		try
		{
			string json = EC39B39B("Logout");
			JObject jObject = JObject.Parse(json);
			return Convert.ToBoolean(jObject["success"]);
		}
		catch (Exception)
		{
		}
		return false;
	}

	public string method_80()
	{
		return EC39B39B("UnlinkInstagram");
	}

	public string C122723F(string string_16)
	{
		string string_17 = "[{\"name\":\"password\", \"value\":\"" + string_16 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("LinkInstagram", string_17);
		JObject jObject = JObject.Parse(json);
		return string.Format("{0}|{1}|{2}|{3}", jObject["success"], jObject["username"], jObject["password"], jObject["email"]);
	}

	private string method_81(int int_8, string string_16)
	{
		return GClass6.smethod_87(int_8, string_16);
	}

	private string method_82(string string_16, string string_17, int int_8, string string_18, string ACAD7999)
	{
		if (method_3())
		{
			return "";
		}
		int tickCount = Environment.TickCount;
		while (true)
		{
			string text = RunCodeChrome($"GetOtpMailKhoiPhuc('{string_16}','{string_17}', {int_8}, '{string_18}')");
			if (!(text != ACAD7999))
			{
				if (Environment.TickCount - tickCount > int_8 * 1000 || method_3())
				{
					break;
				}
				method_40(3.0);
				continue;
			}
			return text;
		}
		return "";
	}

	private string method_83(int int_8, string string_16, string string_17, int CA1F611E)
	{
		if (method_3() || method_4())
		{
			return "";
		}
		return RunCodeChrome($"ResolveImageMicrosoft({int_8}, '{string_16}', '{string_17}', {CA1F611E})");
	}

	private string method_84()
	{
		int num = GClass21.smethod_0("configHotmail").method_4("typePassword");
		string text = GClass21.smethod_0("configHotmail").method_1("txtPassChiDinh");
		if (num == 0)
		{
			return method_81(15, "a_A_0");
		}
		return text.smethod_1(2);
	}

	private (string mailKp, string passMailKp) method_85(string A7B5B4A0)
	{
		bool bool_ = GClass21.smethod_0("configHotmail").method_5("ckbThemKyTuGetnada");
		int num = GClass21.smethod_0("configHotmail").method_4("typeKyTu");
		string text = GClass21.smethod_0("configHotmail").method_1("txtKyTuChiDinh");
		string text2 = "";
		string item = "";
		switch (GClass21.smethod_0("configHotmail").method_4("cbbTypeEmail"))
		{
		case 0:
			text2 = GClass21.smethod_0("configHotmail").method_1("cbbDomainGetnada", "getnada.com");
			break;
		case 1:
			text2 = GClass21.smethod_0("configHotmail").method_1("cbbDomainMoakt", "teml.net");
			break;
		case 2:
			text2 = GClass21.smethod_0("configHotmail").method_1("txtDomainGenerator");
			break;
		case 3:
			text2 = "otpgmail.com";
			break;
		case 4:
			text2 = "mailnesia.com";
			break;
		case 5:
			text2 = "smvmail.com";
			break;
		case 8:
			text2 = GClass21.smethod_0("configHotmail").method_1("cbbDomainMailtula", "mailtula.com");
			break;
		case 9:
			text2 = GClass21.smethod_0("configHotmail").method_1("txtDomainMailtm");
			item = GClass6.smethod_87(10, "a_A_0");
			break;
		}
		string item2 = RunCodeChrome($"GenerateRecoveryMail('{A7B5B4A0}', {method_7(bool_)}, {num}, '{text}', '{text2}')");
		return (item2, item);
	}

	public string method_86(string FCA9B93F, string E59B1FB8, string string_16, string string_17, GClass8 gclass8_0 = null)
	{
		FCA9B93F = FCA9B93F.Trim();
		E59B1FB8 = E59B1FB8.Trim();
		string_16 = string_16.Trim();
		string_17 = string_17.Trim();
		if (gclass8_0 == null)
		{
			gclass8_0 = new GClass8();
		}
		bool flag = gclass8_0.method_5("UnlockHotmail");
		bool flag2 = gclass8_0.method_5("ThemMailKhoiPhuc2");
		int int_ = GClass21.smethod_0("configRegHotmail").method_4("typeCaptcha");
		string string_18 = GClass21.smethod_0("configRegHotmail").method_1("txtCaptcha_" + int_);
		int num = GClass21.smethod_0("configHotmail").method_4("nudTimeoutGetOtpGetnada", 60);
		string text = GClass21.smethod_0("configHotmail").method_3("lstProxyGetnada").smethod_7();
		if (string.IsNullOrEmpty(text))
		{
			text = string_11;
		}
		int num2 = num + 60;
		int num3 = num;
		int cA1F611E = 60;
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		gClass.method_6("mailRecover", string_16);
		gClass.method_6("passMailRecover", string_17);
		gClass.method_6("passmail", E59B1FB8);
		if (flag2)
		{
			method_14("https://login.live.com/login.srf?wa=wsignin1.0&rpsnv=159&ct=1725608543&rver=7.5.2156.0&wp=SA_20MIN&wreply=https%3A%2F%2Faccount.live.com%2Fpassword%2Fchange%3Frefd%3Daccount.microsoft.com%26fref%3Dhome.banner.changepwd%26uaid%3D0a801d2df34b466a81ca4fd348ad36c5&lc=1033&id=38936&mkt=en-US&uaid=0a801d2df34b466a81ca4fd348ad36c5");
		}
		else if (flag)
		{
			method_14(GClass21.smethod_0("configHotmail").method_1("cbbWebLogin", "https://www.microsoft.com/vi-vn/microsoft-365/"));
		}
		else
		{
			method_14("https://login.live.com/login.srf?wa=wsignin1.0&rpsnv=15&ct=1691141884&rver=7.0.6737.0&wp=MBI_SSL&wreply=https%3a%2f%2foutlook.live.com%2fowa%2f%3fnlp%3d1%26RpsCsrfState%3dd7a5dc50-1baa-7441-e411-465bdcd16528&id=292841&aadredir=1&CBCXT=out&lw=1&fl=dob%2cflname%2cwld&cobrandid=90015");
		}
		method_40(1.0);
		int num4 = 0;
		int num5 = 10;
		int num6 = 0;
		int num7 = num3 / 10;
		string text2 = "";
		int num8 = 0;
		int num9 = 2;
		int num10 = 0;
		int num11 = 3;
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		string string_19 = "https://outlook.live.com/mail/0/";
		int tickCount = Environment.TickCount;
		while (true)
		{
			string text7 = D817272A(0.0, new List<string>
			{
				"[name=\"loginfmt\"][aria-required=\"true\"]", "[name=\"passwd\"][aria-required=\"true\"]", "#iLandingViewAction", "#btnAskLater", "[name=\"iProofEmail\"]", "[name=\"EmailAddress\"]", "[name=\"DontShowAgain\"]", "#O365_MainLink_Me,#mectrl_viewAccount", "#StartAction", "#iOttText",
				"#iCancel", "#iLooksGood", "[data-task=\"signin\"],#mectrl_main_trigger", "#idA_PWD_SwitchToPassword", "#loadingScreen", "#iSelectProofAction", "#iVerifyText", "#iResetPasswordAction", "#iResetSuccessAction", "[name=\"passwd\"]",
				"[name=\"loginfmt\"]", "#idDiv_SAOTCS_Proofs", "[id^=\"c-shellmenu_custom_outline_newtab_signin_\"]"
			});
			if (text7 != "")
			{
				num4 = 0;
			}
			string text8 = text7;
			string text9 = text8;
			uint num12 = Class145.AE114F16(text9);
			if (num12 <= 2053805095)
			{
				if (num12 <= 926608917)
				{
					if (num12 <= 160560651)
					{
						if (num12 != 61418301)
						{
							if (num12 == 160560651 && text9 == "#iLandingViewAction")
							{
								goto IL_0494;
							}
						}
						else if (text9 == "#iResetSuccessAction")
						{
							F51C9FAA(text7);
							goto IL_11c4;
						}
					}
					else if (num12 != 261348265)
					{
						if (num12 != 853575775)
						{
							if (num12 == 926608917 && text9 == "[name=\"passwd\"][aria-required=\"true\"]")
							{
								goto IL_0b57;
							}
						}
						else if (text9 == "[name=\"loginfmt\"]")
						{
							goto IL_0349;
						}
					}
					else if (text9 == "[name=\"DontShowAgain\"]")
					{
						F51C9FAA(text7);
						method_40(1.0);
						F51C9FAA("#idSIButton9, #acceptButton");
						goto IL_11c4;
					}
				}
				else if (num12 <= 1208005370)
				{
					if (num12 != 1020151071)
					{
						if (num12 != 1144402631)
						{
							if (num12 == 1208005370 && text9 == "#loadingScreen")
							{
								num4++;
								if (num4 >= 5)
								{
									num4 = 0;
									F49F5326();
								}
								goto IL_11c4;
							}
						}
						else if (text9 == "[name=\"loginfmt\"][aria-required=\"true\"]")
						{
							goto IL_0349;
						}
					}
					else if (text9 == "#iCancel")
					{
						F51C9FAA(text7);
						goto IL_11c4;
					}
				}
				else if (num12 != 1311303583)
				{
					if (num12 != 1599624365)
					{
						if (num12 == 2053805095 && text9 == "#O365_MainLink_Me,#mectrl_viewAccount")
						{
							if (!method_13().Contains("https://outlook.live.com/"))
							{
								method_14(string_19);
							}
							gClass.method_6("success", true);
							break;
						}
					}
					else if (text9 == "[data-task=\"signin\"],#mectrl_main_trigger")
					{
						if (method_28("a[id*=\"_rememberedAccount_\"]") && E1A06100("a[id*=\"_rememberedAccount_\"]"))
						{
							method_14(string_19);
						}
						else
						{
							F51C9FAA(text7);
						}
						goto IL_11c4;
					}
				}
				else if (text9 == "#btnAskLater")
				{
					goto IL_0494;
				}
				goto IL_1077;
			}
			if (num12 <= 2668522881u)
			{
				if (num12 > 2440571791u)
				{
					if (num12 != 2548005543u)
					{
						if (num12 != 2620677736u)
						{
							if (num12 == 2668522881u && text9 == "#iOttText")
							{
								if (method_28("#iFinishViewAction") && E1A06100("#iFinishViewAction"))
								{
									F51C9FAA("#iFinishViewAction");
								}
								else if (method_28("#iCollectProofsViewAlternate") && E1A06100("#iCollectProofsViewAlternate"))
								{
									F51C9FAA("#iCollectProofsViewAlternate");
								}
								else if (method_28("#iReviewProofsViewAction") && E1A06100("#iReviewProofsViewAction"))
								{
									F51C9FAA("#iReviewProofsViewAction");
								}
								else if (method_28("#iRepeatCompromisedViewAction") && E1A06100("#iRepeatCompromisedViewAction"))
								{
									F51C9FAA("#iRepeatCompromisedViewAction");
								}
								else if (method_28("#iShowSkip") && E1A06100("#iShowSkip"))
								{
									F51C9FAA("#iShowSkip");
								}
								else if (method_28("[name=\"proof\"]") && E1A06100("[name=\"proof\"]"))
								{
									string text10 = method_16("var x=[]; document.querySelectorAll('[name=\"proof\"]').forEach(e => {x.push(e.value)}); return x.join('|');");
									if (!text10.Contains("@"))
									{
										gClass.method_6("error", "Xác minh phone");
										break;
									}
									if (string_16 == "")
									{
										gClass.method_6("error", "Xác minh mail khôi phục");
										break;
									}
									string text11 = "";
									MatchCollection matchCollection = Regex.Matches(text10, "\\@(.*?)\\|");
									foreach (Match item in matchCollection)
									{
										if (string_16.Split('@')[1] == item.Groups[1].Value)
										{
											text11 = item.Groups[1].Value;
											break;
										}
									}
									if (text11 == "")
									{
										gClass.method_6("error", "Mail khôi phục không khớp");
										break;
									}
									method_16("document.querySelectorAll('[name=\"proof\"]').forEach(e=>{if(e.getAttribute('value').includes('" + text11 + "')) e.click()})");
									method_40(1.0);
									F51C9FAA("#iNext");
								}
								else if (method_28("#maincontent #iPassword") && E1A06100("#maincontent #iPassword"))
								{
									if (C1A4FA34("#maincontent #iPassword") == "")
									{
										E59B1FB8 = method_84();
										gClass.method_6("passmail", E59B1FB8);
										D4AB1315("#maincontent #iPassword", E59B1FB8);
										method_40(1.0);
									}
									F51C9FAA("#iPasswordViewAction");
								}
								else if (!(string_16 == ""))
								{
									num6++;
									text5 = method_82(string_16, string_17, 10, text, text2);
									switch (text5)
									{
									case "":
										break;
									default:
										goto IL_09ba;
									case "too_many_requests":
										goto IL_1425;
									case "fail":
										goto IL_143b;
									}
									if (num6 >= num7)
									{
										gClass.method_6("error", "Không lấy được otp");
										break;
									}
								}
								goto IL_11c4;
							}
						}
						else if (text9 == "#StartAction")
						{
							gClass.method_6("error", "Hotmail bị khóa (1)");
							break;
						}
					}
					else if (text9 == "#iSelectProofAction")
					{
						text3 = B2906888("#proofInput0Error");
						if (!(text3 != ""))
						{
							if (method_28("//input[contains(@name,\"ProofOption\")][./following-sibling::span[contains(text(),'" + string_16.Split('@')[1] + "')]]"))
							{
								F51C9FAA("//input[contains(@name,\"ProofOption\")][./following-sibling::span[contains(text(),'" + string_16.Split('@')[1] + "')]]");
								method_40(2.0);
								text2 = method_82(string_16, string_17, 0, text, "");
								if (!(text2 == "fail"))
								{
									B6806203("input[name*=\"Email\"], input[type=\"email\"]");
									D4AB1315("input[name*=\"Email\"], input[type=\"email\"]", string_16.Split('@')[0]);
									method_40(2.0);
									F51C9FAA(text7);
									goto IL_11c4;
								}
								gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
								break;
							}
							gClass.method_6("error", "Mail khôi phục không đu\u0301ng");
							break;
						}
						gClass.method_6("error", "Lô\u0303i reset pass");
						break;
					}
					goto IL_1077;
				}
				if (num12 != 2170474919u)
				{
					if (num12 != 2221530851u)
					{
						if (num12 != 2440571791u || !(text9 == "#iVerifyText"))
						{
							goto IL_1077;
						}
						num6++;
						text5 = method_82(string_16, string_17, 10, text, text2);
						switch (text5)
						{
						case "":
							break;
						default:
							goto IL_054b;
						case "too_many_requests":
							goto IL_138b;
						case "fail":
							goto IL_13a1;
						}
						if (num6 >= num7)
						{
							gClass.method_6("error", "Không lấy được otp");
							break;
						}
					}
					else
					{
						if (!(text9 == "#idA_PWD_SwitchToPassword"))
						{
							goto IL_1077;
						}
						F51C9FAA(text7);
					}
				}
				else
				{
					if (!(text9 == "#iResetPasswordAction"))
					{
						goto IL_1077;
					}
					text3 = method_16("return document.querySelector('#pNewPwdErrorArea').innerText");
					if (text3 != "" && E1A06100("#pNewPwdErrorArea"))
					{
						gClass.method_6("error", "Lỗi khi nhập pass mới");
						break;
					}
					if (C1A4FA34("#iPassword") == "")
					{
						E59B1FB8 = method_84();
						gClass.method_6("passmail", E59B1FB8);
						D4AB1315("#iPassword", E59B1FB8);
						method_40(1.0);
						D4AB1315("#iRetypePassword", E59B1FB8);
						method_40(1.0);
					}
					F51C9FAA(text7);
				}
			}
			else
			{
				if (num12 <= 3815666825u)
				{
					if (num12 != 3002727654u)
					{
						if (num12 != 3751185834u)
						{
							if (num12 == 3815666825u && text9 == "[name=\"passwd\"]")
							{
								goto IL_0b57;
							}
						}
						else if (text9 == "#iLooksGood")
						{
							F51C9FAA(text7);
							goto IL_11c4;
						}
					}
					else if (text9 == "[name=\"iProofEmail\"]")
					{
						method_40(3.0);
						text3 = B2906888("#iProofInputError");
						if (!(text3 != ""))
						{
							if (!method_28("#iCollectPhoneViewSkip") || !E1A06100("#iCollectPhoneViewSkip"))
							{
								if (method_28("[name=\"proof\"]"))
								{
									string text12 = method_16("var x=[]; document.querySelectorAll('[name=\"proof\"]').forEach(e => {x.push(e.value)}); return x.join('|');");
									if (!text12.Contains("@"))
									{
										gClass.method_6("error", "Xác minh phone");
										break;
									}
									if (string_16 == "")
									{
										gClass.method_6("error", "Xác minh mail khôi phục");
										break;
									}
									string text13 = "";
									MatchCollection matchCollection2 = Regex.Matches(text12, "\\@(.*?)\\|");
									foreach (Match item2 in matchCollection2)
									{
										if (string_16.Split('@')[1] == item2.Groups[1].Value)
										{
											text13 = item2.Groups[1].Value;
											break;
										}
									}
									if (text13 == "")
									{
										gClass.method_6("error", "Mail khôi phục không khớp");
										break;
									}
									method_16("document.querySelectorAll('[name=\"proof\"]').forEach(e=>{if(e.getAttribute('value').includes('" + text13 + "')) e.click()})");
									method_40(1.0);
								}
								if (!(string_16 == ""))
								{
									text2 = method_82(string_16, string_17, 0, text, "");
									if (!(text2 == "fail"))
									{
										D4AB1315(text7, string_16.Split('@')[0]);
										method_40(1.0);
										F51C9FAA("#iSelectProofAction");
										goto IL_11c4;
									}
									gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
									break;
								}
								gClass.method_6("error", "Xác minh mail khôi phục");
								break;
							}
							gClass.method_6("error", "Hotmail bị khóa (2)");
							break;
						}
						gClass.method_6("error", "Sai mail khôi phục");
						break;
					}
					goto IL_1077;
				}
				if (num12 != 3911541265u)
				{
					if (num12 != 4022600828u)
					{
						if (num12 != 4109521859u || !(text9 == "[name=\"EmailAddress\"]"))
						{
							goto IL_1077;
						}
						if (method_28("#iEmailSection") && !E1A06100("#iEmailSection"))
						{
							E081CF9A("#iEmailSection");
						}
						else if (method_28("#iShowSkip") && E1A06100("#iShowSkip"))
						{
							F51C9FAA("#iShowSkip");
						}
						else
						{
							string text14 = method_87(FCA9B93F, E59B1FB8, string_16, string_17);
							GClass8 gClass2 = new GClass8(text14, bool_0: true);
							if (!gClass2.method_5("success"))
							{
								gClass.method_6("error", "Yêu cầu add mail khôi phục");
								break;
							}
							string_16 = gClass2.method_1("mailRecover");
							string_17 = gClass2.method_1("passMailRecover");
							gClass.method_6("mailRecover", string_16);
							gClass.method_6("passMailRecover", string_17);
							method_14(string_19);
						}
					}
					else if (!(text9 == "#idDiv_SAOTCS_Proofs"))
					{
						goto IL_1077;
					}
				}
				else
				{
					if (!(text9 == "[id^=\"c-shellmenu_custom_outline_newtab_signin_\"]"))
					{
						goto IL_1077;
					}
					method_14(string_19);
				}
			}
			goto IL_11c4;
			IL_138b:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_13a1:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_054b:
			text2 = text5;
			B6806203(text7);
			D4AB1315(text7, text5);
			method_40(1.0);
			F51C9FAA("#iVerifyIdentityAction");
			goto IL_11c4;
			IL_0b57:
			if (method_28("[id^=\"wlspispHIPBimg\"]"))
			{
				string text15 = method_16("var img=document.querySelector('[id^=\"wlspispHIPBimg\"]');var d=document.createElement('canvas');d.height=96;d.width=216;var ctx=d.getContext('2d');ctx.drawImage(img,0,0);var x=d.toDataURL(); return x").Replace("data:image/png;base64,", "");
				if (!(text15 == "") && !(text15 == "iVBORw0KGgoAAAANSUhEUgAAANgAAABgCAYAAAB/ubz1AAAAAXNSR0IArs4c6QAAAjZJREFUeF7t0zERAAAIAzHq3zQqfgsCOuT4nSNAIBNYtmyYAIETmCcgEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEHrwyAGGfbFR9AAAAAElFTkSuQmCC"))
				{
					num10++;
					if (num10 > num11)
					{
						gClass.method_6("error", "Captcha");
						break;
					}
					text4 = method_83(int_, string_18, text15, cA1F611E);
					if (text4 == "")
					{
						F51C9FAA("[id^=\"wlspispHIPNew\"]");
					}
					else
					{
						D4AB1315("[id^=\"wlspispSolutionElement\"]", text4);
						method_40(1.0);
						D4AB1315(text7, E59B1FB8);
						method_40(1.0);
						F51C9FAA("#idSIButton9");
					}
				}
			}
			else
			{
				text6 = D817272A(0.0, new List<string> { "#passwordError", "[data-testid=\"inputComponentWrapper\"] [role=\"alert\"]" });
				text3 = B2906888(text6);
				if (text3 != "")
				{
					string text16 = D817272A(0.0, new List<string>
					{
						"#idA_IL_ForgotPassword0",
						text6 + " span"
					});
					if (text16 != "" && string_16 != "")
					{
						F51C9FAA(text16);
						goto IL_11c4;
					}
					num8++;
					if (num8 >= num9)
					{
						gClass.method_6("error", "Sai passmail");
						break;
					}
				}
				if (!(C1A4FA34(text7) != ""))
				{
					D4AB1315(text7, E59B1FB8);
					method_40(1.0);
					F51C9FAA("#idSIButton9");
				}
			}
			goto IL_11c4;
			IL_11c4:
			if (!method_3())
			{
				if (Environment.TickCount - tickCount < num2 * 1000)
				{
					method_40(1.0);
					continue;
				}
				gClass.method_6("error", "timeout");
				break;
			}
			gClass.method_6("error", "chrome_closed");
			break;
			IL_143b:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_0494:
			F51C9FAA(text7);
			goto IL_11c4;
			IL_0349:
			if (C1A4FA34(text7) != "")
			{
				text6 = D817272A(0.0, new List<string> { "#usernameError", "[data-testid=\"inputComponentWrapper\"] [role=\"alert\"]" });
				text3 = B2906888(text6);
				if (text3 != "")
				{
					gClass.method_6("error", "Sai email");
					break;
				}
			}
			else
			{
				B6806203(text7);
				D4AB1315(text7, FCA9B93F);
				method_40(1.0);
				F51C9FAA("#idSIButton9");
			}
			goto IL_11c4;
			IL_09ba:
			text2 = text5;
			B6806203(text7);
			D4AB1315(text7, text5);
			method_40(1.0);
			F51C9FAA("#iVerifyCodeAction,#iNext");
			goto IL_11c4;
			IL_1425:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_1077:
			if (method_28("#iNext") && E1A06100("#iNext"))
			{
				F51C9FAA("#iNext");
			}
			else
			{
				string text17 = method_13();
				if (text17.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					F51C9FAA("button");
				}
				else
				{
					string text18 = method_5();
					if (text17.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text17.StartsWith("https://account.live.com/error.aspx?errcode=") || text17.Contains("chrome-error://chromewebdata/") || text18.Contains("Ref A:") || text18.Contains("Service Unavailable"))
					{
						num4++;
						if (num4 >= 5)
						{
							num4 = 0;
							method_14(string_19);
						}
					}
					else if (text17.StartsWith("https://www.office.com/?auth="))
					{
						method_14(string_19);
					}
					else if (method_28("#app button"))
					{
						F51C9FAA("#app button");
					}
					else if (method_28(".refreshPageButton"))
					{
						method_16("refreshPage();");
					}
					else
					{
						if (num4 >= num5)
						{
							break;
						}
						num4++;
					}
				}
			}
			goto IL_11c4;
		}
		if (!gClass.method_5("success") && gClass.method_1("error") == "")
		{
			gClass.method_6("error", "fail");
		}
		return gClass.method_10();
	}

	public string method_87(string A7BA3C1E, string CA01D122, string BF0D57BE, string string_16)
	{
		int num = GClass21.smethod_0("configHotmail").method_4("nudTimeoutGetOtpGetnada", 60);
		string text = GClass21.smethod_0("configHotmail").method_3("lstProxyGetnada").smethod_7();
		if (string.IsNullOrEmpty(text))
		{
			text = string_11;
		}
		int num2 = num + 60;
		int num3 = num;
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		gClass.method_6("mailRecover", BF0D57BE);
		gClass.method_6("passMailRecover", string_16);
		gClass.method_6("passmail", CA01D122);
		string string_17 = "https://account.live.com/proofs/Add?uaid=50148bd952d946c6bfd5a8e09f28f510&mpSplit=2&apt=2";
		method_14(string_17);
		method_40(1.0);
		int tickCount = Environment.TickCount;
		int num4 = 0;
		int num5 = 10;
		int num6 = 0;
		int num7 = num3 / 10;
		string text2 = "";
		bool flag = false;
		string text3 = "";
		string text4 = "";
		while (true)
		{
			string text5 = D817272A(0.0, new List<string> { "[name=\"EmailAddress\"]", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "#idTxtBx_SAOTCC_OTC", "#O365_MainLink_Me", "#iCancel", "[name=\"passwd\"][aria-required=\"true\"]" });
			if (text5 != "")
			{
				num4 = 0;
			}
			string text6 = text5;
			string text7 = text6;
			uint num8 = Class145.AE114F16(text7);
			if (num8 <= 3797872910u)
			{
				if (num8 > 1020151071)
				{
					if (num8 != 3188555620u)
					{
						if (num8 == 3797872910u && text7 == "#O365_MainLink_Me")
						{
							break;
						}
					}
					else if (text7 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation")
					{
						text3 = method_16("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
						if (!(text3 != ""))
						{
							text2 = method_82(BF0D57BE, string_16, 0, text, "");
							if (!(text2 == "fail"))
							{
								B6806203(text5);
								D4AB1315(text5, BF0D57BE.Split('*')[0]);
								method_40(1.0);
								F51C9FAA("#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]");
								goto IL_0668;
							}
							gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
							break;
						}
						gClass.method_6("error", "Xác minh mail khôi phục cũ");
						break;
					}
					goto IL_04bd;
				}
				if (num8 != 926608917)
				{
					if (num8 != 1020151071 || !(text7 == "#iCancel"))
					{
						goto IL_04bd;
					}
					F51C9FAA(text5);
				}
				else
				{
					if (!(text7 == "[name=\"passwd\"][aria-required=\"true\"]"))
					{
						goto IL_04bd;
					}
					text3 = method_16("return document.querySelector('#passwordError').innerText");
					if (text3 != "")
					{
						gClass.method_6("error", "Sai passmail");
						break;
					}
					if (!(C1A4FA34(text5) != ""))
					{
						D4AB1315(text5, CA01D122);
						method_40(1.0);
						F51C9FAA("#idSIButton9");
					}
				}
			}
			else if (num8 <= 3966638439u)
			{
				if (num8 != 3858357123u)
				{
					if (num8 != 3966638439u || !(text7 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]"))
					{
						goto IL_04bd;
					}
					flag = false;
					num6++;
					text4 = method_82(BF0D57BE, string_16, 10, text, text2);
					switch (text4)
					{
					case "":
						break;
					default:
						goto IL_0314;
					case "too_many_requests":
						goto IL_0781;
					case "fail":
						goto IL_0797;
					}
					if (num6 >= num7)
					{
						gClass.method_6("error", "Không lấy được otp");
						break;
					}
				}
				else
				{
					if (!(text7 == "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]"))
					{
						goto IL_04bd;
					}
					if (flag)
					{
						break;
					}
					if (BF0D57BE == "")
					{
						gClass.method_6("error", "Xác minh mail khôi phục cũ");
						if (B2906888(text5).Contains("+"))
						{
							gClass.method_6("error", "Xác minh phone cũ");
						}
						break;
					}
					if (F9AC8B01("[role=\"listitem\"]") > 1)
					{
						text5 = "//*[@role='listitem'][.//*[contains(text(),'" + BF0D57BE.Split('@')[1] + "')]]";
						if (!method_28(text5))
						{
							gClass.method_6("error", "Xác minh mail khôi phục cũ");
							break;
						}
						F51C9FAA(text5);
					}
					else
					{
						F51C9FAA(text5);
					}
				}
			}
			else if (num8 != 4109521859u)
			{
				if (num8 != 4138054670u || !(text7 == "#idTxtBx_SAOTCC_OTC"))
				{
					goto IL_04bd;
				}
				if (!(BF0D57BE == ""))
				{
					num6++;
					text4 = method_82(BF0D57BE, string_16, 10, text, text2);
					switch (text4)
					{
					case "":
						break;
					default:
						goto IL_0474;
					case "too_many_requests":
						goto IL_0817;
					case "fail":
						goto IL_082a;
					}
					if (num6 >= num7)
					{
						gClass.method_6("error", "Không lấy được otp");
						break;
					}
				}
			}
			else
			{
				if (!(text7 == "[name=\"EmailAddress\"]"))
				{
					goto IL_04bd;
				}
				text3 = method_16("return document.querySelector('#EmailError').innerText");
				if (text3 != "")
				{
					if (!(text3.Contains("This is already part of your security info") && flag))
					{
						flag = false;
						gClass.method_6("error", "Lỗi khi nhập mail khôi phục");
					}
					break;
				}
				if (C1A4FA34(text5) == "")
				{
					(string mailKp, string passMailKp) tuple = method_85(A7BA3C1E);
					BF0D57BE = tuple.mailKp;
					string_16 = tuple.passMailKp;
					text2 = method_82(BF0D57BE, string_16, 0, text, "");
					if (text2 == "fail")
					{
						gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
						break;
					}
					B6806203(text5);
					D4AB1315(text5, BF0D57BE);
					method_40(1.0);
				}
				F51C9FAA("#iNext");
			}
			goto IL_0668;
			IL_0668:
			if (!method_3())
			{
				if (Environment.TickCount - tickCount < num2 * 1000)
				{
					method_40(1.0);
					continue;
				}
				gClass.method_6("error", "timeout");
				break;
			}
			gClass.method_6("error", "chrome_closed");
			break;
			IL_0314:
			text2 = text4;
			B6806203(text5);
			D4AB1315(text5, text4);
			method_40(1.0);
			F51C9FAA("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
			flag = true;
			goto IL_0668;
			IL_0781:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_0474:
			text2 = text4;
			B6806203(text5);
			D4AB1315(text5, text4);
			method_40(1.0);
			F51C9FAA("#idSubmit_SAOTCC_Continue");
			goto IL_0668;
			IL_082a:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_0817:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_0797:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_04bd:
			if (method_28("#iNext") && E1A06100("#iNext"))
			{
				F51C9FAA("#iNext");
			}
			else
			{
				string text8 = method_13();
				if (text8.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					F51C9FAA("button");
				}
				else
				{
					string text9 = method_5();
					if (text8.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text8.StartsWith("https://account.live.com/error.aspx?errcode=") || text8.Contains("chrome-error://chromewebdata/") || text9.Contains("Ref A:") || text9.Contains("Service Unavailable"))
					{
						num4++;
						if (num4 >= 5)
						{
							num4 = 0;
							method_14(string_17);
						}
					}
					else if (method_28(".refreshPageButton"))
					{
						method_16("refreshPage();");
					}
					else
					{
						if (num4 >= num5)
						{
							break;
						}
						num4++;
					}
				}
			}
			goto IL_0668;
		}
		if (!gClass.method_5("success") && gClass.method_1("error") == "")
		{
			if (flag)
			{
				gClass.method_6("success", true);
				gClass.method_6("mailRecover", BF0D57BE);
				gClass.method_6("passMailRecover", string_16);
			}
			else
			{
				gClass.method_6("error", "Add mail khôi phục thất bại");
			}
		}
		return gClass.method_10();
	}

	public string CFA16E94(string string_16, string B5BE5182, string string_17, string string_18)
	{
		string text = GClass21.smethod_0("configHotmail").method_3("lstProxyGetnada").smethod_7();
		if (string.IsNullOrEmpty(text))
		{
			text = string_11;
		}
		int num = 120;
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		gClass.method_6("passmail", B5BE5182);
		gClass.method_6("mailRecover", string_17);
		gClass.method_6("passMailRecover", string_18);
		string string_19 = "https://account.live.com/proofs/manage/additional?mkt=en-US&refd=account.microsoft.com&refp=security";
		method_14(string_19);
		method_40(1.0);
		int tickCount = Environment.TickCount;
		int num2 = 0;
		int num3 = 10;
		int num4 = 0;
		int num5 = 6;
		string text2 = "";
		string text3 = "";
		string text4 = "";
		while (true)
		{
			string text5 = D817272A(0.0, new List<string> { "[id*=\"Email\"]", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby=\"errorText Verify your identity\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "#idTxtBx_SAOTCC_OTC", "#iCancel", "[name=\"passwd\"][aria-required=\"true\"]" });
			if (text5 != "")
			{
				num2 = 0;
			}
			string text6 = text5;
			string text7 = text6;
			uint num6 = Class145.AE114F16(text7);
			if (num6 <= 2372484142u)
			{
				if (num6 != 926608917)
				{
					if (num6 != 1020151071)
					{
						if (num6 != 2372484142u || !(text7 == "#idDiv_SAOTCS_Proofs,[aria-labelledby=\"errorText Verify your identity\"]"))
						{
							goto IL_04be;
						}
						if (string_17 == "")
						{
							gClass.method_6("error", "Xác minh mail khôi phục cũ");
							if (B2906888(text5).Contains("+"))
							{
								gClass.method_6("error", "Xác minh phone cũ");
							}
							break;
						}
						if (F9AC8B01("[role=\"listitem\"]") > 1)
						{
							text5 = "//*[@role='listitem'][.//*[contains(text(),'" + string_17.Split('@')[1] + "')]]";
							if (!method_28(text5))
							{
								gClass.method_6("error", "Xác minh mail khôi phục cũ");
								break;
							}
							F51C9FAA(text5);
						}
						else
						{
							F51C9FAA(text5);
						}
					}
					else
					{
						if (!(text7 == "#iCancel"))
						{
							goto IL_04be;
						}
						F51C9FAA(text5);
					}
				}
				else
				{
					if (!(text7 == "[name=\"passwd\"][aria-required=\"true\"]"))
					{
						goto IL_04be;
					}
					text3 = method_16("return document.querySelector('#passwordError').innerText");
					if (text3 != "")
					{
						gClass.method_6("error", "Sai passmail");
						break;
					}
					if (!(C1A4FA34(text5) != ""))
					{
						B6806203(text5);
						D4AB1315(text5, B5BE5182);
						method_40(1.0);
						F51C9FAA("#idSIButton9");
					}
				}
			}
			else if (num6 <= 3966638439u)
			{
				if (num6 != 3188555620u)
				{
					if (num6 != 3966638439u || !(text7 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]"))
					{
						goto IL_04be;
					}
					num4++;
					text4 = method_82(string_17, string_18, 10, text, text2);
					switch (text4)
					{
					case "":
						break;
					default:
						goto IL_02bb;
					case "too_many_requests":
						goto IL_0797;
					case "fail":
						goto IL_07ac;
					}
					if (num4 >= num5)
					{
						gClass.method_6("error", "Không lấy được otp");
						break;
					}
				}
				else
				{
					if (!(text7 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation"))
					{
						goto IL_04be;
					}
					text3 = method_16("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
					if (text3 != "")
					{
						gClass.method_6("error", "Xác minh mail khôi phục cũ");
						break;
					}
					text2 = method_82(string_17, string_18, 0, text, "");
					if (text2 == "fail")
					{
						gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
						break;
					}
					B6806203(text5);
					D4AB1315(text5, string_17.Split('*')[0]);
					method_40(1.0);
					F51C9FAA("#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]");
				}
			}
			else if (num6 != 4138054670u)
			{
				if (num6 != 4170035877u || !(text7 == "[id*=\"Email\"]"))
				{
					goto IL_04be;
				}
				if (method_28("[name=\"EmailAddress\"]") && E1A06100("[name='EmailAddress']"))
				{
					text5 = "[name='EmailAddress']";
					text3 = method_16("return document.querySelector('#EmailError').innerText");
					if (text3 != "")
					{
						string_17 = "";
						gClass.method_6("error", "Lỗi khi nhập mail khôi phục");
						break;
					}
					if (C1A4FA34(text5) == "")
					{
						(string mailKp, string passMailKp) tuple = method_85(string_16);
						string_17 = tuple.mailKp;
						string_18 = tuple.passMailKp;
						text2 = method_82(string_17, string_18, 0, text, "");
						if (text2 == "fail")
						{
							gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
							break;
						}
						B6806203(text5);
						D4AB1315(text5, string_17);
						method_40(1.0);
					}
					F51C9FAA("#iNext");
				}
				else
				{
					if (!method_28("#iBtn_action"))
					{
						for (int i = 0; i < 2; i++)
						{
							List<string> list = JArray.Parse(RunCodeChrome("GetMailKhoiPhuc()")).Values<string>().ToList();
							if (list.Count != 0)
							{
								if (list.Count != 1)
								{
									RunCodeChrome("XoaMailKhoiPhuc('" + string_17 + "')");
									F49F5326();
									continue;
								}
								gClass.method_6("success", true);
								break;
							}
							gClass.method_6("error", "Không ti\u0300m thâ\u0301y mail kp");
							break;
						}
						break;
					}
					F51C9FAA("#iBtn_action");
				}
			}
			else
			{
				if (!(text7 == "#idTxtBx_SAOTCC_OTC"))
				{
					goto IL_04be;
				}
				if (!(string_17 == ""))
				{
					num4++;
					text4 = method_82(string_17, string_18, 10, text, text2);
					switch (text4)
					{
					case "":
						break;
					default:
						goto IL_0636;
					case "too_many_requests":
						goto IL_08b8;
					case "fail":
						goto IL_08ca;
					}
					if (num4 >= num5)
					{
						gClass.method_6("error", "Không lấy được otp");
						break;
					}
				}
			}
			goto IL_0669;
			IL_08ca:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_02bb:
			text2 = text4;
			B6806203(text5);
			D4AB1315(text5, text4);
			method_40(1.0);
			F51C9FAA("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
			goto IL_0669;
			IL_04be:
			if (method_28("#iNext") && E1A06100("#iNext"))
			{
				F51C9FAA("#iNext");
			}
			else
			{
				string text8 = method_13();
				if (text8.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					F51C9FAA("button");
				}
				else
				{
					string text9 = method_5();
					if (text8.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text8.StartsWith("https://account.live.com/error.aspx?errcode=") || text8.Contains("chrome-error://chromewebdata/") || text9.Contains("Ref A:") || text9.Contains("Service Unavailable"))
					{
						num2++;
						if (num2 >= 5)
						{
							num2 = 0;
							method_14(string_19);
						}
					}
					else if (method_28(".refreshPageButton"))
					{
						method_16("refreshPage();");
					}
					else
					{
						if (num2 >= num3)
						{
							break;
						}
						num2++;
					}
				}
			}
			goto IL_0669;
			IL_0669:
			if (!method_3())
			{
				if (Environment.TickCount - tickCount < num * 1000)
				{
					method_40(1.0);
					continue;
				}
				gClass.method_6("error", "timeout");
				break;
			}
			gClass.method_6("error", "chrome_closed");
			break;
			IL_0636:
			text2 = text4;
			B6806203(text5);
			D4AB1315(text5, text4);
			method_40(1.0);
			F51C9FAA("#idSubmit_SAOTCC_Continue");
			goto IL_0669;
			IL_08b8:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_07ac:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_0797:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
		}
		if (!gClass.method_5("success") && gClass.method_1("error") == "")
		{
			gClass.method_6("error", "Xóa mail khôi phục thất bại");
		}
		gClass.method_6("mailRecover", string_17);
		gClass.method_6("passMailRecover", string_18);
		return gClass.method_10();
	}

	public string method_88(string string_16, string string_17, string D8BB7CA7, string string_18)
	{
		int num = GClass21.smethod_0("configHotmail").method_4("nudTimeoutGetOtpGetnada", 60);
		string text = GClass21.smethod_0("configHotmail").method_3("lstProxyGetnada").smethod_7();
		if (string.IsNullOrEmpty(text))
		{
			text = string_11;
		}
		int num2 = num + 60;
		int num3 = num;
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		gClass.method_6("passmail", string_17);
		gClass.method_6("mailRecover", D8BB7CA7);
		gClass.method_6("passMailRecover", string_18);
		string string_19 = "https://account.live.com/password/change?refd=account.microsoft.com&fref=home.banner.changepwd";
		method_14(string_19);
		method_40(1.0);
		int tickCount = Environment.TickCount;
		int num4 = 0;
		int num5 = 10;
		int num6 = 0;
		int num7 = num3 / 10;
		bool flag = false;
		string text2 = "";
		string text3 = "";
		while (true)
		{
			string text4 = D817272A(0.0, new List<string> { "[name=\"EmailAddress\"]", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby=\"errorText Verify your identity\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "#idTxtBx_SAOTCC_OTC", "#iCancel", "#iCurPassword", "#O365_MainLink_Me", "[name=\"passwd\"]" });
			if (text4 != "")
			{
				num4 = 0;
			}
			string text5 = text4;
			string text6 = text5;
			uint num8 = Class145.AE114F16(text6);
			if (num8 <= 3508380156u)
			{
				if (num8 <= 2372484142u)
				{
					if (num8 != 1020151071)
					{
						if (num8 != 2372484142u || !(text6 == "#idDiv_SAOTCS_Proofs,[aria-labelledby=\"errorText Verify your identity\"]"))
						{
							goto IL_05e0;
						}
						if (D8BB7CA7 == "")
						{
							gClass.method_6("error", "Xác minh mail khôi phục cũ");
							if (B2906888(text4).Contains("+"))
							{
								gClass.method_6("error", "Xác minh phone cũ");
							}
							break;
						}
						if (F9AC8B01("[role=\"listitem\"]") > 1)
						{
							text4 = "//*[@role='listitem'][.//*[contains(text(),'" + D8BB7CA7.Split('@')[1] + "')]]";
							if (!method_28(text4))
							{
								gClass.method_6("error", "Xác minh mail khôi phục cũ");
								break;
							}
							F51C9FAA(text4);
						}
						else
						{
							F51C9FAA(text4);
						}
					}
					else
					{
						if (!(text6 == "#iCancel"))
						{
							goto IL_05e0;
						}
						F51C9FAA(text4);
					}
				}
				else if (num8 != 3188555620u)
				{
					if (num8 != 3508380156u || !(text6 == "#iCurPassword"))
					{
						goto IL_05e0;
					}
					string text7 = method_16("return document.querySelector('#pPwdErrorArea').innerText");
					if (text7 != "" && E1A06100("#pPwdErrorArea"))
					{
						flag = false;
						gClass.method_6("error", "Lỗi khi nhập pass mới");
						break;
					}
					text7 = method_16("return document.querySelector('#pNewPwdErrorArea').innerText");
					if (text7 != "" && E1A06100("#pNewPwdErrorArea"))
					{
						flag = false;
						gClass.method_6("error", "Lỗi khi nhập pass mới");
						break;
					}
					if (C1A4FA34(text4) == "")
					{
						D4AB1315(text4, string_17);
						method_40(1.0);
						string text8 = method_84();
						D4AB1315("#iPassword", text8);
						method_40(1.0);
						D4AB1315("#iRetypePassword", text8);
						method_40(1.0);
						gClass.method_6("passmail", text8);
					}
					if (F51C9FAA("#UpdatePasswordAction"))
					{
						flag = true;
					}
				}
				else
				{
					if (!(text6 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation"))
					{
						goto IL_05e0;
					}
					string text7 = method_16("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
					if (text7 != "")
					{
						gClass.method_6("error", "Xác minh mail khôi phục cũ");
						break;
					}
					text2 = method_82(D8BB7CA7, string_18, 0, text, "");
					if (text2 == "fail")
					{
						gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
						break;
					}
					B6806203(text4);
					D4AB1315(text4, D8BB7CA7.Split('*')[0]);
					method_40(1.0);
					F51C9FAA("#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]");
				}
			}
			else if (num8 <= 3815666825u)
			{
				if (num8 != 3797872910u)
				{
					if (num8 != 3815666825u || !(text6 == "[name=\"passwd\"]"))
					{
						goto IL_05e0;
					}
					if (flag)
					{
						break;
					}
					string text7 = method_16("return document.querySelector('#passwordError').innerText");
					if (text7 != "")
					{
						gClass.method_6("error", "Sai passmail");
						break;
					}
					if (!(C1A4FA34(text4) != ""))
					{
						D4AB1315(text4, string_17);
						method_40(1.0);
						F51C9FAA("#idSIButton9");
					}
				}
				else
				{
					if (!(text6 == "#O365_MainLink_Me"))
					{
						goto IL_05e0;
					}
					if (flag)
					{
						break;
					}
					method_14(string_19);
				}
			}
			else if (num8 != 3966638439u)
			{
				if (num8 != 4109521859u)
				{
					if (num8 != 4138054670u || !(text6 == "#idTxtBx_SAOTCC_OTC"))
					{
						goto IL_05e0;
					}
					if (!(D8BB7CA7 == ""))
					{
						num6++;
						text3 = method_82(D8BB7CA7, string_18, 10, text, text2);
						switch (text3)
						{
						case "":
							break;
						default:
							goto IL_04e8;
						case "too_many_requests":
							goto IL_0925;
						case "fail":
							goto IL_093b;
						}
						if (num6 >= num7)
						{
							gClass.method_6("error", "Không lấy được otp");
							break;
						}
					}
				}
				else
				{
					if (!(text6 == "[name=\"EmailAddress\"]"))
					{
						goto IL_05e0;
					}
					string text7 = method_16("return document.querySelector('#EmailError').innerText");
					if (text7 != "")
					{
						D8BB7CA7 = "";
						gClass.method_6("error", "Lỗi khi nhập mail khôi phục");
						break;
					}
					if (C1A4FA34(text4) == "")
					{
						(string mailKp, string passMailKp) tuple = method_85(string_16);
						D8BB7CA7 = tuple.mailKp;
						string_18 = tuple.passMailKp;
						text2 = method_82(D8BB7CA7, string_18, 0, text, "");
						if (text2 == "fail")
						{
							gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
							break;
						}
						B6806203(text4);
						D4AB1315(text4, D8BB7CA7);
						method_40(1.0);
					}
					F51C9FAA("#iNext");
				}
			}
			else
			{
				if (!(text6 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]"))
				{
					goto IL_05e0;
				}
				num6++;
				text3 = method_82(D8BB7CA7, string_18, 10, text, text2);
				switch (text3)
				{
				case "":
					break;
				default:
					goto IL_0748;
				case "too_many_requests":
					goto IL_09b7;
				case "fail":
					goto IL_09ca;
				}
				if (num6 >= num7)
				{
					gClass.method_6("error", "Không lấy được otp");
					break;
				}
			}
			goto IL_077b;
			IL_09b7:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_05e0:
			if (method_28("#iNext") && E1A06100("#iNext"))
			{
				F51C9FAA("#iNext");
			}
			else
			{
				string text9 = method_13();
				if (text9.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					F51C9FAA("button");
				}
				else
				{
					string text10 = method_5();
					if (text9.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text9.StartsWith("https://account.live.com/error.aspx?errcode=") || text9.Contains("chrome-error://chromewebdata/") || text10.Contains("Ref A:") || text10.Contains("Service Unavailable"))
					{
						num4++;
						if (num4 >= 5)
						{
							num4 = 0;
							method_14(string_19);
						}
					}
					else if (method_28(".refreshPageButton"))
					{
						method_16("refreshPage();");
					}
					else
					{
						if (num4 >= num5)
						{
							break;
						}
						num4++;
					}
				}
			}
			goto IL_077b;
			IL_077b:
			if (!method_3())
			{
				if (Environment.TickCount - tickCount < num2 * 1000)
				{
					method_40(1.0);
					continue;
				}
				gClass.method_6("error", "timeout");
				break;
			}
			gClass.method_6("error", "chrome_closed");
			break;
			IL_0925:
			gClass.method_6("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_0748:
			text2 = text3;
			B6806203(text4);
			D4AB1315(text4, text3);
			method_40(1.0);
			F51C9FAA("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
			goto IL_077b;
			IL_093b:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_09ca:
			gClass.method_6("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_04e8:
			text2 = text3;
			B6806203(text4);
			D4AB1315(text4, text3);
			method_40(1.0);
			F51C9FAA("#idSubmit_SAOTCC_Continue");
			goto IL_077b;
		}
		if (flag)
		{
			gClass.method_6("success", true);
		}
		if (!gClass.method_5("success") && gClass.method_1("error") == "")
		{
			gClass.method_6("error", "Đổi pass thất bại");
		}
		gClass.method_6("mailRecover", D8BB7CA7);
		gClass.method_6("passMailRecover", string_18);
		return gClass.method_10();
	}

	public string B809F40B()
	{
		return EC39B39B("UnlockProfile");
	}

	public bool method_89(bool bool_9)
	{
		string string_ = $"[{{\"name\":\"isEnable\", \"value\":\"{bool_9}\", \"type\":\"bool\"}}]";
		string json = EC39B39B("ProfessionalMode", string_);
		JObject jObject = JObject.Parse(json);
		return Convert.ToBoolean(jObject["success"]);
	}

	public void A337273E(string string_16, string AC1C532B, string B1224906)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "1", "January" },
			{ "2", "February" },
			{ "3", "March" },
			{ "4", "April" },
			{ "5", "May" },
			{ "6", "June" },
			{ "7", "July" },
			{ "8", "August" },
			{ "9", "September" },
			{ "10", "October" },
			{ "11", "November" },
			{ "12", "December" }
		};
		string_16 = string_16.Trim();
		AC1C532B = dictionary[AC1C532B.Trim()];
		B1224906 = B1224906.Trim();
		method_14("https://accountscenter.facebook.com/personal_info/birthday/?entrypoint=edit_basic_info&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = D817272A(0.0, new List<string> { "//*[@role=\"dialog\"]//*[text()=\"Your birthday was updated\"]", "//*[@role=\"dialog\"][.//*[text()=\"Birthday\"]]//*[@role=\"button\"][.//*[text()=\"Edit\"]]" });
			string text2 = text;
			string text3 = text2;
			if (!(text3 == "//*[@role=\"dialog\"]//*[text()=\"Your birthday was updated\"]"))
			{
				if (text3 == "//*[@role=\"dialog\"][.//*[text()=\"Birthday\"]]//*[@role=\"button\"][.//*[text()=\"Edit\"]]")
				{
					if (method_28("//*[@role=\"combobox\"][.//*[text()=\"Month\"]]"))
					{
						if (method_28("//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[text()=\"Confirm\"]]"))
						{
							F51C9FAA("//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[text()=\"Confirm\"]]");
							method_40(2.0);
							D38FD12D("//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[text()=\"Confirm\"]]", 60);
							break;
						}
						F51C9FAA("//*[@role=\"combobox\"][.//*[text()=\"Month\"]]");
						method_40(2.0);
						method_19("//*[@aria-label=\"Select Month\" and @role=\"listbox\"]//*[@role=\"option\"][.//*[text()=\"" + AC1C532B + "\"]]");
						method_40(1.0);
						F51C9FAA("//*[@role=\"combobox\"][.//*[text()=\"Day\"]]");
						method_40(2.0);
						method_19("//*[@aria-label=\"Select Day\" and @role=\"listbox\"]//*[@role=\"option\"][.//*[text()=\"" + string_16 + "\"]]");
						method_40(1.0);
						F51C9FAA("//*[@role=\"combobox\"][.//*[text()=\"Year\"]]");
						method_40(2.0);
						method_19("//*[@aria-label=\"Select Year\" and @role=\"listbox\"]//*[@role=\"option\"][.//*[text()=\"" + B1224906 + "\"]]");
						method_40(1.0);
						method_19("//*[@role=\"button\"][.//*[text()=\"Save\"]]");
						method_40(2.0);
					}
					else
					{
						if (method_28("//*[@role=\"dialog\"]//*[contains(text(),\"limit to how many times you can change your birthday\")]"))
						{
							break;
						}
						F51C9FAA(text);
					}
				}
			}
			else
			{
				F51C9FAA("//*[@role=\"dialog\"][.//*[text()=\"Your birthday was updated\"]]//*[@aria-label=\"Close\"]");
			}
			method_40(2.0);
		}
	}

	public GClass8 method_90(string string_16)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		method_14("https://accountscenter.facebook.com/profiles/" + method_36() + "/username/?entrypoint=fb_account_center&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (true)
		{
			if (!method_3() && !method_4())
			{
				if (Environment.TickCount - tickCount < num * 1000)
				{
					string text = D817272A(0.0, new List<string> { "//input[./following-sibling::*[text()=\"Username\"]]" });
					string text2 = text;
					string text3 = text2;
					if (text3 == "//input[./following-sibling::*[text()=\"Username\"]]")
					{
						if (method_28("//*[contains(text(),\"currently unable to choose a username\")]"))
						{
							gClass.method_6("error", "Không thể đổi nickname");
							return gClass;
						}
						if (C1A4FA34(text) == string_16)
						{
							if (method_28("//*[contains(text(),\"is not available\") or contains(text(),\"be at least 5 characters\")]"))
							{
								gClass.method_6("error", "Nickname không hợp lệ");
								return gClass;
							}
							if (method_28("//*[@role=\"button\" and @aria-disabled=\"true\"]//*[text()=\"Done\"]"))
							{
								goto IL_015c;
							}
							method_56();
							method_19("//*[@role=\"button\"]//*[text()=\"Done\"]");
							method_40(2.0);
							if (E899EB84(() => C497E611(0) || method_28("//*[text()=\"Leave page?\"]"), 60))
							{
								break;
							}
						}
						C68A3308(text);
						D4AB1315(text, string_16);
					}
					goto IL_015c;
				}
				gClass.method_6("error", "timeout");
			}
			else
			{
				gClass.method_6("error", "chrome_closed");
			}
			return gClass;
			IL_015c:
			method_40(2.0);
		}
		gClass.method_6("success", true);
		return gClass;
	}

	public string method_91()
	{
		return EC39B39B("XoaThietBiTinCay");
	}

	public string method_92()
	{
		try
		{
			string text = method_37();
			string text2 = "";
			string text3 = method_36();
			string bAAD = "https://www.facebook.com/api/graphql/";
			string aEBFB3A = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables=%7B%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + text3 + "%22%2C%22entry_point%22%3A%22SETTINGS%22%2C%22node_id%22%3A%22PUBLIC_POSTS_FOLLOWERS%22%2C%22update_value%22%3A0%2C%22update_value_string%22%3A%220%22%7D%7D&server_timestamps=true&doc_id=9096161553759589";
			string json = E2081328(bAAD, aEBFB3A);
			return JObject.Parse(json)["data"]!["xfb_update_usf_general_selector"]!["setting_value_text"]!.ToString();
		}
		catch (Exception)
		{
		}
		return "";
	}

	public string EC88D384(string string_16, string E882D22D)
	{
		string string_17 = "[{\"name\":\"password\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"email\", \"value\":\"" + E882D22D + "\", \"type\":\"text\"}]";
		return EC39B39B("RemoveEmailMfb", string_17);
	}

	public string method_93(string string_16, int int_8)
	{
		string string_17 = $"[{{\"name\":\"password\", \"value\":\"{string_16}\", \"type\":\"text\"}},{{\"name\":\"typeWeb\", \"value\":\"{int_8}\", \"type\":\"number\"}}]";
		return EC39B39B("RemovePhone", string_17);
	}

	public bool method_94()
	{
		if (Boolean_6)
		{
			return true;
		}
		if (method_13().Contains("1501092823525282"))
		{
			return false;
		}
		bool result;
		if (result = EC39B39B("CheckFbBlock") == "true")
		{
			Boolean_6 = true;
		}
		return result;
	}

	internal string D8883116(string string_16)
	{
		if (!GClass6.A634CC94(string_16))
		{
			string_16 = GClass6.smethod_83("https://facebook.com/" + string_16);
		}
		if (GClass6.A634CC94(string_16))
		{
			string string_17 = "[{\"name\":\"id\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"fa2\", \"value\":\"" + String_4 + "\", \"type\":\"text\"}]";
			return EC39B39B("CrawlPostWWW", string_17);
		}
		string string_18 = "[{\"name\":\"id\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"fa2\", \"value\":\"" + String_4 + "\", \"type\":\"text\"}]";
		return EC39B39B("CrawlPost", string_18);
	}

	internal bool D79CD009(int int_8, GClass8 gclass8_0, int int_9 = -1)
	{
		string text = gclass8_0.method_1("reaction");
		bool flag = gclass8_0.method_5("postAds");
		string string_ = "[{\"name\":\"reaction\", \"value\":\"" + text + "\", \"type\":\"text\"}" + $",{{\"name\":\"indexPost\", \"value\":\"{int_9}\", \"type\":\"number\"}}" + $",{{\"name\":\"postAds\", \"value\":\"{flag}\", \"type\":\"bool\"}}]";
		string fC919D = "";
		switch (int_8)
		{
		case 1:
			fC919D = "ReactionWWW";
			break;
		case 2:
			fC919D = "ReactionMfb";
			break;
		case 3:
			fC919D = "ReactionMbasic";
			break;
		}
		string json = EC39B39B(fC919D, string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_95(string AA23A4BD)
	{
		AA23A4BD = AA23A4BD.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string string_ = "[{\"name\":\"content\", \"value\":\"" + AA23A4BD + "\", \"type\":\"text\"}]";
		string json = EC39B39B("DanhGiaPageWWW", string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal string F8938E06(bool bool_9, List<string> list_0)
	{
		string string_ = $"[{{\"name\":\"isAnswer\", \"value\":\"{bool_9}\", \"type\":\"bool\"}}" + ",{\"name\":\"answer\", \"value\":\"" + string.Join("\\\\n", list_0).Replace("\"", "\\\"") + "\", \"type\":\"text\"}]";
		int num = C3250D05();
		string json = "";
		switch (num)
		{
		case 1:
			json = EC39B39B("JoinGroupWWW", string_);
			break;
		case 3:
			json = EC39B39B("JoinGroupMbasic", string_);
			break;
		}
		JObject jObject = JObject.Parse(json);
		if (!Convert.ToBoolean(jObject["success"]))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
			return jObject["error"]!.ToString();
		}
		return "success";
	}

	internal string method_96(int int_8, int D63D9E29, int int_9, int int_10, bool bool_9, List<string> list_0)
	{
		string string_ = $"[{{\"name\":\"nudSoLuongFrom\", \"value\":\"{int_8}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudSoLuongTo\", \"value\":\"{D63D9E29}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayFrom\", \"value\":\"{int_9}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayTo\", \"value\":\"{int_10}\", \"type\":\"number\"}}" + $",{{\"name\":\"ckbTuDongTraLoiCauHoi\", \"value\":\"{bool_9}\", \"type\":\"bool\"}}" + ",{\"name\":\"lstCauTraLoi\", \"value\":\"" + string.Join("\\\\n", list_0).Replace("\"", "\\\"") + "\", \"type\":\"text\"}]";
		string json = EC39B39B("JoinGroupDeXuatWWW", string_);
		JObject jObject = JObject.Parse(json);
		if (!Convert.ToBoolean(jObject["success"]))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
			return jObject["error"]!.ToString();
		}
		return "success";
	}

	internal bool method_97(string DD8D68A7)
	{
		string string_ = "[{\"name\":\"name\", \"value\":\"" + DD8D68A7 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("Rename", string_);
		JObject jObject = JObject.Parse(json);
		return Convert.ToBoolean(jObject["success"]);
	}

	internal bool method_98(string string_16, string string_17)
	{
		bool result = false;
		string_17 = GClass6.C61F4EB9(string_17);
		while (true)
		{
			if (BBABFCAB == "")
			{
				BBABFCAB = C1037035();
				if (BBABFCAB == "")
				{
					break;
				}
			}
			string string_18 = "https://graph.beta.facebook.com/" + string_16 + "/comments?access_token=" + BBABFCAB + "&method=post&message=" + GClass6.BE26A78F(string_17);
			method_14(string_18);
			string text = method_5();
			if (!text.Contains("\"id\""))
			{
				if (new Class53("", "", "", "", 0, "").EEB11317(text))
				{
					BBABFCAB = "";
					continue;
				}
				if (new Class53("", "", "", "", 0, "").method_4(text))
				{
					Boolean_6 = true;
				}
				break;
			}
			result = true;
			break;
		}
		return result;
	}

	internal bool method_99(string string_16, string string_17)
	{
		bool result = false;
		string_17 = GClass6.C61F4EB9(string_17);
		while (true)
		{
			if (BBABFCAB == "")
			{
				BBABFCAB = C1037035();
				if (BBABFCAB == "")
				{
					break;
				}
			}
			string string_18 = "https://graph.facebook.com/me/feed?link=" + GClass6.BE26A78F(string_16.StartsWith("https:") ? string_16 : ("https://facebook.com/" + string_16)) + "&access_token=" + BBABFCAB + "&method=post&privacy={'value':'EVERYONE'}&message=" + GClass6.BE26A78F(string_17);
			method_14(string_18);
			string text = method_5();
			if (!text.Contains("\"id\""))
			{
				if (new Class53("", "", "", "", 0, "").EEB11317(text))
				{
					BBABFCAB = "";
					continue;
				}
				if (new Class53("", "", "", "", 0, "").method_4(text))
				{
					Boolean_6 = true;
				}
				break;
			}
			result = true;
			break;
		}
		return result;
	}

	internal bool E9924C9B(int C5386F14, GClass8 A50DC832, int int_8 = -1)
	{
		string text = A50DC832.method_1("content").Replace("\r\n", "\n").Replace("\n", "\\\\n")
			.Replace("\"", "\\\"");
		string text2 = A50DC832.method_1("image").Replace("\\", "\\\\\\\\");
		bool flag = A50DC832.method_5("ckbDeleteComment");
		int num = A50DC832.method_4("nudDelayDeleteFrom");
		int num2 = A50DC832.method_4("nudDelayDeleteTo");
		bool flag2 = A50DC832.method_5("ckbEditComment");
		int num3 = A50DC832.method_4("nudDelayEditFrom");
		int num4 = A50DC832.method_4("nudDelayEditTo");
		string text3 = A50DC832.method_1("contentEdit").Replace("\r\n", "\n").Replace("\n", "\\\\n")
			.Replace("\"", "\\\"");
		bool flag3 = A50DC832.method_5("postAds");
		string string_ = "[{\"name\":\"content\", \"value\":\"" + text + "\", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + text2 + "\", \"type\":\"text\"}" + $",{{\"name\":\"ckbDeleteComment\", \"value\":\"{flag}\", \"type\":\"bool\"}}" + $",{{\"name\":\"nudDelayDeleteFrom\", \"value\":\"{num}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayDeleteTo\", \"value\":\"{num2}\", \"type\":\"number\"}}" + $",{{\"name\":\"ckbEditComment\", \"value\":\"{flag2}\", \"type\":\"bool\"}}" + $",{{\"name\":\"nudDelayEditFrom\", \"value\":\"{num3}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayEditTo\", \"value\":\"{num4}\", \"type\":\"number\"}}" + ",{\"name\":\"contentEdit\", \"value\":\"" + text3 + "\", \"type\":\"text\"}" + $",{{\"name\":\"indexPost\", \"value\":\"{int_8}\", \"type\":\"number\"}}" + $",{{\"name\":\"postAds\", \"value\":\"{flag3}\", \"type\":\"bool\"}}]";
		string fC919D = "";
		switch (C5386F14)
		{
		case 1:
			fC919D = "CommentWWW";
			break;
		case 2:
			fC919D = "CommentMfb";
			break;
		case 3:
			fC919D = "CommentMbasic";
			break;
		}
		string json = EC39B39B(fC919D, string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if ((result = Convert.ToBoolean(jObject["success"])) && jObject["commentId"]!.ToString() != "" && !flag)
		{
			lock (E638E032.A10ED28A)
			{
				File.AppendAllText("output\\comment_" + DateTime.Now.ToString("dd_MM_yyyy") + ".txt", D21BA33B + "|https://fb.com/" + jObject["commentId"]?.ToString() + Environment.NewLine);
				return result;
			}
		}
		Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		return result;
	}

	internal bool DFB5F58D(int CC33A6A6, GClass8 FC36571F, int int_8 = -1)
	{
		bool flag = FC36571F.method_5("postAds");
		string text = FC36571F.method_1("content").Replace("\r\n", "\n").Replace("\n", "\\\\n")
			.Replace("\"", "\\\"");
		string string_ = "[{\"name\":\"content\", \"value\":\"" + text + "\", \"type\":\"text\"}" + $",{{\"name\":\"indexPost\", \"value\":\"{int_8}\", \"type\":\"number\"}}" + $",{{\"name\":\"postAds\", \"value\":\"{flag}\", \"type\":\"bool\"}}]";
		string fC919D = "";
		switch (CC33A6A6)
		{
		case 1:
			fC919D = "ShareWallWWW";
			break;
		case 2:
			fC919D = "ShareWallMfb";
			break;
		case 3:
			fC919D = "ShareWallMbasic";
			break;
		}
		string json = EC39B39B(fC919D, string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_100(int DC374EAB, GClass8 gclass8_0, int int_8 = -1)
	{
		int num = gclass8_0.method_4("soLuongFrom");
		int num2 = gclass8_0.method_4("soLuongTo");
		int num3 = gclass8_0.method_4("delayFrom");
		int num4 = gclass8_0.method_4("delayTo");
		string text = gclass8_0.method_1("content").Replace("\r\n", "\n").Replace("\n", "\\\\n")
			.Replace("\"", "\\\"");
		string string_ = "[{\"name\":\"content\", \"value\":\"" + text + "\", \"type\":\"text\"}" + $",{{\"name\":\"soLuongFrom\", \"value\":\"{num}\", \"type\":\"number\"}}" + $",{{\"name\":\"soLuongTo\", \"value\":\"{num2}\", \"type\":\"number\"}}" + $",{{\"name\":\"delayFrom\", \"value\":\"{num3}\", \"type\":\"number\"}}" + $",{{\"name\":\"delayTo\", \"value\":\"{num4}\", \"type\":\"number\"}}" + $",{{\"name\":\"indexPost\", \"value\":\"{int_8}\", \"type\":\"number\"}}]";
		string fC919D = "";
		switch (DC374EAB)
		{
		case 1:
			fC919D = "ShareMessWWW";
			break;
		case 2:
			fC919D = "ShareMessMfb";
			break;
		case 3:
			fC919D = "ShareMessMbasic";
			break;
		}
		string json = EC39B39B(fC919D, string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool E320DE05(int int_8, string F9A5D593, string C3090F28, bool bool_9 = false, List<string> D7112784 = null)
	{
		C3090F28 = C3090F28.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string text = "";
		if (D7112784 != null)
		{
			text = string.Join("|", D7112784);
			text = text.Replace("\\", "\\\\\\\\");
		}
		string string_ = "[{\"name\":\"content\", \"value\":\"" + C3090F28 + "\", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + text + "\", \"type\":\"text\"}" + $",{{\"name\":\"isUseBackground\", \"value\":\"{bool_9}\", \"type\":\"bool\"}}" + ",{\"name\":\"link\", \"value\":\"" + F9A5D593 + "\", \"type\":\"text\"}" + $",{{\"name\":\"typeObject\", \"value\":\"{int_8}\", \"type\":\"number\"}}]";
		string json = EC39B39B("DangBaiWWW", string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
			if (Boolean_6)
			{
			}
		}
		return result;
	}

	internal bool method_101(string string_16, List<string> B22538A2 = null)
	{
		string_16 = string_16.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string text = "";
		if (B22538A2 != null)
		{
			text = string.Join("|", B22538A2);
			text = text.Replace("\\", "\\\\\\\\");
		}
		string string_17 = "[{\"name\":\"content\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = EC39B39B("DangBaiMbasic", string_17);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool B48A60B1(string string_16, string B6088427)
	{
		string_16 = string_16.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		B6088427 = B6088427.Replace("\\", "\\\\\\\\");
		string string_17 = "[{\"name\":\"content\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + B6088427 + "\", \"type\":\"text\"}" + $",{{\"name\":\"timeout\", \"value\":\"{60}\", \"type\":\"bool\"}}]";
		int num = C3250D05();
		string json = "";
		switch (num)
		{
		case 1:
			json = EC39B39B("UpAvatarWWW", string_17);
			break;
		case 3:
			json = EC39B39B("UpAvatarMbasic", string_17);
			break;
		}
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_102(string FD9C733C, string D71DF116)
	{
		FD9C733C = FD9C733C.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		D71DF116 = D71DF116.Replace("\\", "\\\\\\\\");
		string string_ = "[{\"name\":\"image\", \"value\":\"" + D71DF116 + "\", \"type\":\"text\"}]";
		int num = C3250D05();
		string json = "";
		switch (num)
		{
		case 1:
			json = EC39B39B("UpCoverWWW", string_);
			break;
		case 3:
			json = EC39B39B("UpCoverMbasic", string_);
			break;
		}
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool B4B8AA87()
	{
		string json = EC39B39B("RoiNhomWWW");
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_103()
	{
		string json = EC39B39B("HuyKetBanWWW");
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_104(string C38E7B3F)
	{
		C38E7B3F = C38E7B3F.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string string_ = "[{\"name\":\"content\", \"value\":\"" + C38E7B3F + "\", \"type\":\"text\"}" + $",{{\"name\":\"timeout\", \"value\":\"{60}\", \"type\":\"bool\"}}]";
		string json = EC39B39B("AddFrameAvatarWWW", string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_105(GClass8 CB85A49F)
	{
		int num = CB85A49F.method_4("nudSoLuongBaiFrom");
		int num2 = CB85A49F.method_4("nudSoLuongBaiTo");
		int num3 = CB85A49F.method_4("nudDelayFrom");
		int num4 = CB85A49F.method_4("nudDelayTo");
		bool flag = CB85A49F.method_5("ckbOnlyDeleteTagPost");
		string string_ = $"[{{\"name\":\"nudSoLuongFrom\", \"value\":\"{num}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudSoLuongTo\", \"value\":\"{num2}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayFrom\", \"value\":\"{num3}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayTo\", \"value\":\"{num4}\", \"type\":\"number\"}}" + $",{{\"name\":\"ckbOnlyDeleteTagPost\", \"value\":\"{flag}\", \"type\":\"bool\"}}]";
		string json = EC39B39B("DeletePost", string_);
		JObject jObject = JObject.Parse(json);
		return Convert.ToBoolean(jObject["success"]);
	}

	internal bool method_106()
	{
		method_14("https://www.facebook.com");
		string text = D817272A(10.0, new List<string> { "[aria-label=\"Lựa chọn khác\"]", "[aria-label=\"Tùy chọn khác\"]", "i[style*=\"XF71Ye-dfez.png\"]", "i[style*=\"Puy01JAc-41.png\"]", "i[style*=\"3aeionTfVlK.png\"]" });
		if (text == "")
		{
			return false;
		}
		method_40(1.0);
		F51C9FAA(text);
		if (D817272A(10.0, new List<string> { "//span[text()=\"Check my account\"]", "//i[contains(@style,\"nwrCcydySV3.png\") or contains(@style,\"xs4o8GcFCU6.png\")]" }) == "")
		{
			return false;
		}
		EC39B39B("Switch282To956");
		return true;
	}

	internal List<string> method_107(string D0030F84, int DE1ABE8D)
	{
		List<string> list = new List<string>();
		if (!method_13().StartsWith("https://mbasic.facebook.com/"))
		{
			method_14("https://mbasic.facebook.com/");
		}
		string text = "https://mbasic.facebook.com/" + D0030F84;
		if (D0030F84.Contains("https://"))
		{
			text = D0030F84.Replace(Regex.Match(D0030F84, "https://.*?facebook").Value, "https://mbasic.facebook");
			D0030F84 = "";
		}
		do
		{
			string input = method_46(text);
			MatchCollection matchCollection = Regex.Matches(input, "top_level_post_id&quot;:&quot;(.*?)&quot;");
			if (matchCollection.Count == 0)
			{
				matchCollection = Regex.Matches(input, "/story\\.php\\?story_fbid=(.*?)&");
			}
			foreach (Match item2 in matchCollection)
			{
				string item = D0030F84 + "_" + item2.Groups[1].Value;
				if (!list.Contains(item))
				{
					list.Add(item);
					if (DE1ABE8D <= list.Count)
					{
						return list;
					}
				}
			}
			if (list.Count == 0 && !text.Contains("timeline"))
			{
				text = "https://mbasic.facebook.com/" + D0030F84 + "?v=timeline";
				continue;
			}
			text = Regex.Match(input, "href=\"(/groups/\\d+\\?bacr.*?)\"").Groups[1].Value;
			if (text == "")
			{
				text = Regex.Match(input, "href=\"(/profile/timeline/stream/\\?cursor=.*?)\"").Groups[1].Value;
			}
			if (text == "" && D0030F84 == "")
			{
				text = Regex.Match(input, "href=\"(/watch/\\?cursor=.*?)\"").Groups[1].Value;
			}
			if (text != "")
			{
				text = "https://mbasic.facebook.com" + text.Replace("&amp;", "&");
			}
		}
		while (text != "" && DE1ABE8D > list.Count);
		return list;
	}

	internal List<string> method_108(string string_16)
	{
		string text = RunCodeChrome("GetNewPostIdFromGroup('" + string_16 + "')");
		return text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	public string method_109(string string_16, ref string C192E818, ref string BC23BA36, ref string DEA58936)
	{
		if (string_14 != "")
		{
			return string_14;
		}
		string_14 = F70BFBB6.smethod_1(string_16, C192E818);
		if (string_14 != "")
		{
			return string_14;
		}
		if (method_3() || method_4())
		{
			(bool success, string error) tuple = method_0();
			var (flag, _) = tuple;
			_ = tuple.error;
			if (!flag)
			{
				return "fail";
			}
		}
		string json = method_86(string_16, C192E818, BC23BA36, DEA58936);
		JObject jObject = JObject.Parse(json);
		if (!Convert.ToBoolean(jObject["success"]))
		{
			return "fail";
		}
		if (jObject["mailRecover"]!.ToString() != "" && jObject["mailRecover"]!.ToString() != BC23BA36)
		{
			BC23BA36 = jObject["mailRecover"]!.ToString();
			DEA58936 = jObject["passMailRecover"]!.ToString();
		}
		if (C192E818 != jObject["passmail"]!.ToString())
		{
			C192E818 = jObject["passmail"]!.ToString();
		}
		string_14 = method_35("live.com");
		return string_14;
	}

	internal void F8230124(string string_16, string string_17 = "")
	{
		string_17 = string_17.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string_16 = string_16.Replace("\\", "\\\\\\\\");
		string string_18 = "[{\"name\":\"image\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"content\", \"value\":\"" + string_17 + "\", \"type\":\"text\"}]";
		EC39B39B("DangStoryWWW", string_18);
	}

	internal bool method_110(string F1BECE8E, string string_16, string string_17, string string_18)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		gClass.method_6("commentId", "");
		string text = "[href^=\"/reactions/picker/?ft_id=" + F1BECE8E + "\"]";
		string text2 = "[href^=\"/comment/replies/?ctoken=\"][href*=\"" + F1BECE8E + "\"]";
		string text3 = "[href^=\"/mbasic/comment/advanced/\"][href*=\"at=edit\"]";
		string string_19 = "[name=\"comment_text\"]";
		string fAA3C = "input[name=\"view_photo\"]";
		string string_20 = "[data-sigil=\"m-raw-file-input\"],[type=\"file\"]";
		if (string_16 != "" && method_28(text))
		{
			method_19(text);
			method_40(2.0);
			if (GClass6.A634CC94(string_16))
			{
				string_16 = "Like|Love|Care|Haha|Wow|Sad|Angry".Split('|')[Convert.ToInt32(string_16)];
			}
			else if (string_16.Contains("|"))
			{
				string_16 = string_16.Split('|').ToList().smethod_7();
			}
			string text4 = string_16.ToLower();
			string text5 = text4;
			switch (Class145.AE114F16(text5))
			{
			case 2267502540u:
				if (text5 == "care")
				{
					string_16 = "16";
				}
				break;
			case 585688324u:
				if (text5 == "wow")
				{
					string_16 = "3";
				}
				break;
			case 199741238u:
				if (text5 == "like")
				{
					string_16 = "1";
				}
				break;
			case 3576140497u:
				if (text5 == "love")
				{
					string_16 = "2";
				}
				break;
			case 3037376254u:
				if (text5 == "angry")
				{
					string_16 = "8";
				}
				break;
			case 4256463021u:
				if (text5 == "haha")
				{
					string_16 = "4";
				}
				break;
			case 3860638727u:
				if (text5 == "sad")
				{
					string_16 = "7";
				}
				break;
			}
			string text6 = "[href^=\"/ufi/reaction/?ft_ent_identifier=" + F1BECE8E + "&reaction_type=" + string_16 + "&\"]";
			if (method_28(text6) && F51C9FAA(text6))
			{
				gClass.method_6("success", true);
				method_40(2.0);
			}
			else
			{
				method_15();
			}
		}
		if ((string_17 != "" || string_18 != "") && method_28(text2))
		{
			method_19(text2);
			method_40(2.0);
			int num = F9AC8B01(text3);
			List<string> list = new List<string>();
			for (int i = 0; i < num; i++)
			{
				string item = method_112(method_9(text3 + "|" + i, "href"), "ctoken=(.*?)&");
				list.Add(item);
			}
			if (string_18 != "")
			{
				method_19(fAA3C);
				method_40(1.0);
				DF8C060A(string_20, string_18);
				method_40(2.0);
			}
			if (string_17 != "")
			{
				D4AB1315(string_19, string_17 + " ");
				method_40(2.0);
			}
			string fAA3C2 = D817272A(0.0, new List<string> { "form [name=\"post\"]", "form [type=\"submit\"]" });
			method_19(fAA3C2);
			int num2 = 60;
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!method_3() && !method_4())
				{
					if (F9AC8B01(text3) > 0)
					{
						num = F9AC8B01(text3);
						for (int j = 0; j < num; j++)
						{
							string text7 = method_112(method_9(text3 + "|" + j, "href"), "ctoken=(.*?)&");
							if (!list.Contains(text7))
							{
								gClass.method_6("commentId", text7);
								gClass.method_6("success", true);
								break;
							}
						}
						if (gClass.method_5("success"))
						{
							break;
						}
					}
					if (!method_94())
					{
						if (Environment.TickCount - tickCount >= num2 * 1000)
						{
							break;
						}
						method_40(1.0);
						continue;
					}
					gClass.method_6("error", "fb_blocked");
					break;
				}
				gClass.method_6("error", "chrome_closed");
				break;
			}
		}
		bool result;
		if (!(result = Convert.ToBoolean(gClass.method_5("success"))))
		{
			Boolean_6 = gClass.method_1("error") == "fb_blocked";
		}
		return result;
	}

	internal bool method_111(string C794F932, string E02C8DB0, string A6AD5520, string string_16)
	{
		if (C794F932.StartsWith("https://"))
		{
			C794F932 = Regex.Match(C794F932, "comment_id=(\\d+)").Groups[1].Value;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		gClass.method_6("commentId", "");
		bool flag = ((A6AD5520 != "") ? true : false);
		bool flag2 = ((string_16 != "") ? true : false);
		if (method_28("[aria-label=\"See all\"]"))
		{
			method_19("[aria-label=\"See all\"]");
			method_40(2.0);
		}
		string text = D817272A(0.0, new List<string>
		{
			"//*[contains(@aria-label, \"Comment by\") or contains(@aria-label, \"Comment as\")][.//*[contains(@href,\"comment_id=" + C794F932 + "\")]]",
			"//*[(contains(@aria-label, \"Comment by\") or contains(@aria-label, \"Comment as\")) and parent::*//*[contains(@aria-label,\"Reply to\") or contains(@aria-label,\"Reply as\") or contains(@aria-label,\"Write a\")]]"
		});
		if (text == "")
		{
			gClass.method_6("error", "not_found_post");
		}
		else
		{
			string text2 = text + "//*[(@aria-label=\"React\" or (contains(@aria-label,\"Change \") and contains(@aria-label,\" reaction\")))]";
			string text3 = text + "//*[text()=\"Reply\"]";
			string text4 = text + "//parent::*//parent::*";
			string text5 = text4 + "//*[contains(@aria-label,\"Reply to\") or contains(@aria-label,\"Reply as\") or contains(@aria-label,\"Write a\")]";
			string string_17 = "(" + text4 + "//input[@type=\"file\"])[last()]";
			string fAA3C = text4 + "//*[@aria-label=\"Comment\"]";
			string text6 = text4 + "//*[@aria-label=\"Edit or delete this\"]";
			if (E02C8DB0 != "" && method_28(text2))
			{
				method_20(text2, 2);
				FB967934(text2);
				method_40(2.0);
				if (GClass6.A634CC94(E02C8DB0))
				{
					E02C8DB0 = "Like|Love|Care|Haha|Wow|Sad|Angry".Split('|')[Convert.ToInt32(E02C8DB0)];
				}
				else if (E02C8DB0.Contains("|"))
				{
					E02C8DB0 = E02C8DB0.Split('|').ToList().smethod_7();
				}
				string text7 = "(//*[@aria-label=\"Reactions\"]//*[contains(@aria-label,\"" + E02C8DB0 + "\")])[last()]";
				if (method_28(text7, 5.0) && method_19(text7))
				{
					gClass.method_6("success", true);
					method_40(2.0);
				}
			}
			if ((flag || flag2) && method_28(text3))
			{
				int num = F9AC8B01(text6);
				List<string> list = new List<string>();
				for (int i = 1; i < num + 1; i++)
				{
					string item = method_112(method_11("(" + text6 + "//ancestor::*[contains(@aria-label,\"Reply by\")])[" + i + "]"), "reply_comment_id=(\\d+)&");
					list.Add(item);
				}
				method_19(text3);
				method_40(2.0);
				if (flag)
				{
					method_20(text5);
					A38B3714(text5, A6AD5520 + " ", CD882EAA: true);
					method_40(2.0);
				}
				if (flag2 && method_28(string_17))
				{
					DF8C060A(string_17, string_16);
					D817272A(60.0, new List<string>
					{
						text4 + "//img[contains(@class,\"scaledImageFit\")]",
						text4 + "//*[@aria-live=\"polite\"]"
					});
					method_40(2.0);
				}
				method_19(fAA3C);
				int num2 = 60;
				int tickCount = Environment.TickCount;
				while (true)
				{
					if (!method_3() && !method_4())
					{
						if (F9AC8B01(text6) <= num)
						{
							if (!method_94())
							{
								if (Environment.TickCount - tickCount >= num2 * 1000)
								{
									break;
								}
								method_40(1.0);
								continue;
							}
							gClass.method_6("error", "fb_blocked");
							break;
						}
						num = F9AC8B01(text6);
						for (int j = 1; j < num + 1; j++)
						{
							string text8 = method_112(method_11("(" + text6 + "//ancestor::*[contains(@aria-label,\"Reply by\")])[" + j + "]"), "reply_comment_id=(\\d+)&");
							if (!list.Contains(text8))
							{
								gClass.method_6("commentId", text8);
								break;
							}
						}
						gClass.method_6("success", true);
						break;
					}
					gClass.method_6("error", "chrome_closed");
					break;
				}
			}
		}
		bool result;
		if (!(result = Convert.ToBoolean(gClass.method_5("success"))))
		{
			Boolean_6 = gClass.method_1("error") == "fb_blocked";
		}
		return result;
	}

	private string method_112(string string_16, string string_17)
	{
		return Regex.Match(string_16, string_17).Groups[1].Value;
	}

	internal bool method_113(int int_8, int int_9, List<string> ED9D5CA1)
	{
		string string_ = "[{\"name\":\"id\", \"value\":\"\", \"type\":\"text\"}" + $",{{\"name\":\"count\", \"value\":\"{int_8}\", \"type\":\"number\"}}" + $",{{\"name\":\"typeInvite\", \"value\":\"{int_9}\", \"type\":\"number\"}}" + ",{\"name\":\"arrNames\", \"value\":\"" + string.Join("|", ED9D5CA1) + "\", \"type\":\"text\"}]";
		string json = EC39B39B("MoiBanBeVaoNhomWWW", string_);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool D2AD1C91(string string_16, string A709D63E)
	{
		string_16 = string_16.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		A709D63E = A709D63E.Replace("\\", "\\\\\\\\");
		string string_17 = "[{\"name\":\"image\", \"value\":\"" + A709D63E + "\", \"type\":\"text\"},{\"name\":\"content\", \"value\":\"" + string_16 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("NhanTinUidWWW", string_17);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_114(string E83BAC94, string string_16)
	{
		E83BAC94 = E83BAC94.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string_16 = string_16.Replace("\\", "\\\\\\\\");
		string string_17 = "[{\"name\":\"image\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"content\", \"value\":\"" + E83BAC94 + "\", \"type\":\"text\"}]";
		string json = EC39B39B("NhanTinUidMfb", string_17);
		JObject jObject = JObject.Parse(json);
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			Boolean_6 = jObject["error"]!.ToString() == "fb_blocked";
		}
		return result;
	}

	public bool method_115()
	{
		if (method_28("[data-sigil$=\"m-overlay-layer\"] form button") && method_28("[style=\"display: none;\"]>[data-sigil$=\"m-overlay-layer\"] form button"))
		{
			return false;
		}
		return DA3199A8(0, "[action*=\"facebook.com/a/friends/profile/add\"] [type=\"submit\"]", "[data-sigil$=\"m-overlay-layer\"] [value=\"OK\"]", "[data-sigil$=\"m-overlay-layer\"] form button", "[data-sigil$=\"m-error-overlay-done\"]", "[data-sigil$=\"m-overlay-layer\"]", "[data-sigil$=\"m-error-overlay-cancel\"]", "[role=\"dialog\"] [aria-label^=\"Add \"]", "div[aria-label=\"OK\" i][role=\"button\"]");
	}

	public List<string> method_116(bool bool_9 = false)
	{
		string propertyName = method_36();
		List<string> list = new List<string>();
		try
		{
			string text = method_37();
			if (!method_13().Contains("https://www.facebook.com/api/graphql"))
			{
				method_14("https://www.facebook.com/api/graphql");
			}
			string json = method_16("async function RequestPost() { var output = ''; try { var response = await fetch('https://www.facebook.com/api/graphql', { method: 'POST', body: 'q=me(){friends}&fb_dtsg=" + text + "', headers: { 'Content-Type': 'application/x-www-form-urlencoded' } }); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestPost(); return c;");
			JObject jObject = JObject.Parse(json);
			int num = jObject[propertyName]!["friends"]!["nodes"].Count();
			for (int i = 0; i < num; i++)
			{
				if (bool_9)
				{
					try
					{
						string text2 = jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString();
						if (GClass6.smethod_63(text2))
						{
							list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString());
						}
					}
					catch
					{
					}
				}
				else
				{
					list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString());
				}
			}
		}
		catch
		{
		}
		return list;
	}

	internal void F13711BD()
	{
		if (method_28("input[role=\"switch\"]"))
		{
			method_16("document.querySelectorAll('input[role=\"switch\"]').forEach(elm => {if (elm.checked!==true) {elm.click();}})");
		}
		method_19("(//div[@role=\"button\"])[last()]");
	}

	internal void D0965732(string DC2C1B2F)
	{
		method_14("https://www.facebook.com/profile.php?locale=en_US");
		method_40(2.0);
		method_54();
		int tickCount = Environment.TickCount;
		int num = 300;
		while (!method_4() && Environment.TickCount - tickCount <= num * 1000 && !method_3())
		{
			string text = D817272A(0.0, new List<string> { "[aria-label=\"Edit bio\" i]", "[aria-label=\"Add bio\" i]", "textarea[aria-label]" });
			switch (text)
			{
			case "[aria-label=\"Edit bio\" i]":
			case "[aria-label=\"Add bio\" i]":
				method_19(text);
				break;
			case "textarea[aria-label]":
				C68A3308(text);
				D4AB1315(text, DC2C1B2F);
				method_40(2.0);
				method_19("[aria-label=\"Save\" i]");
				method_40(2.0);
				D38FD12D("[aria-label=\"Save\" i]", 60);
				return;
			}
			method_40(2.0);
		}
	}

	internal bool method_117()
	{
		if (String_9.Split(':').Length > 1)
		{
			method_14("https://ifconfig.co/ip");
			method_40(1.0);
			string text = B2906888("body").Trim();
			if (text.Split('.').Length != 4 && text.Split(':').Length != 8)
			{
				return false;
			}
		}
		return true;
	}

	internal void method_118(bool D3B54080)
	{
		int int_ = 0;
		D52D062C(D3B54080, ref int_);
	}

	internal void D52D062C(bool C201B30F, ref int int_8)
	{
		try
		{
			if (method_3() || method_4())
			{
				GEnum2_0 = GEnum2.const_1;
				return;
			}
			method_54();
			C902C933();
			if (method_119())
			{
				GEnum2_0 = GEnum2.AEBDAE01;
			}
			else if (C892B1B0())
			{
				GEnum2_0 = GEnum2.E0B2481F;
			}
			else
			{
				if ((C3250D05() != 1 && method_28("[href=\"/\"]")) || method_94())
				{
					return;
				}
				if (C3250D05() == 2 && method_28("[href^=\"/a/preferences.php?fast_switch_site\"]"))
				{
					DA3199A8(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
				}
				if (method_13().StartsWith("https://free.facebook.com/") || method_28("[href^=\"/upsell/advanced_upsell/in_line\"]"))
				{
					DA3199A8(0, "[href^=\"/upsell/advanced_upsell/in_line\"]");
					DA3199A8(5, "#upsell_upgrade_confirm_button");
					int_8 = 1;
				}
				string text = method_13();
				if (text.Contains("facebook.com/error/index.php"))
				{
					method_14("https://www.facebook.com/notifications");
					method_40(2.0);
					if (F51C9FAA("[role=\"complementary\"] [role=\"toolbar\"] [aria-pressed]|1"))
					{
						method_40(2.0);
					}
					if (F51C9FAA("[role=\"complementary\"] [role=\"grid\"] [role=\"row\"] a|0"))
					{
						method_40(2.0);
					}
					method_14(text);
					method_40(2.0);
				}
				if (method_28("[href^=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]"))
				{
					FB967934("[href^=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]");
					DA3199A8(5, "[action^=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button");
					int_8 = 1;
				}
				if (method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
				{
					method_17("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
					if (method_28("#qf_skip_dialog_skip_link", 5.0))
					{
						method_17("#qf_skip_dialog_skip_link");
					}
					int_8 = 1;
				}
				if (method_28("[href^=\"/a/nux/wizard/nav.php?step=search&skip\"]"))
				{
					method_17("[href^=\"/a/nux/wizard/nav.php?step=search&skip\"]");
					int_8 = 1;
				}
				if (method_119())
				{
					GEnum2_0 = GEnum2.AEBDAE01;
					return;
				}
				if (method_121())
				{
					GEnum2_0 = GEnum2.const_4;
					return;
				}
				string text2 = "";
				if (C201B30F)
				{
					text = method_24() + "/login";
					text2 = method_46(text);
				}
				if (text2 == "")
				{
					text2 = method_5();
				}
				if (text2 == "-2")
				{
					GEnum2_0 = GEnum2.const_1;
				}
				else if (Regex.IsMatch(text2, "login_form") || text2.Contains("/login/?next"))
				{
					if (method_28("[href*=\"/login/?next\"]"))
					{
						F51C9FAA("[href*=\"/login/?next\"]");
					}
					GEnum2_0 = GEnum2.AEBDAE01;
				}
				else if (Regex.IsMatch(text2, "login_profile_form") || Regex.IsMatch(text2, "/login/device-based/validate-p") || Regex.IsMatch(text2, "aria-label=\"Log in\"") || Convert.ToBoolean(method_16("var kq=false;if(document.querySelector('#mErrorView')!=null && !document.querySelector('#mErrorView').getAttribute('style').includes('display:none')) kq=true;return kq+''")) || Regex.IsMatch(text2, "href=\"https://m.facebook.com/login.php") || Regex.IsMatch(text2, "href=\"https://mobile.facebook.com/login.php"))
				{
					GEnum2_0 = GEnum2.AEBDAE01;
				}
				else if (method_120())
				{
					GEnum2_0 = GEnum2.F2005C17;
				}
				else if (C892B1B0())
				{
					GEnum2_0 = GEnum2.E0B2481F;
				}
				else if (text2.Contains("error-information-popup-content") || text2.Contains("suggestionsSummaryList"))
				{
					GEnum2_0 = GEnum2.A63A5505;
				}
				return;
			}
		}
		catch
		{
		}
	}

	private bool method_119()
	{
		return RunCodeChrome("CheckFbLogout()").ToLower() == "true";
	}

	public bool method_120(string string_16 = "")
	{
		if (string_16 == "")
		{
			string_16 = method_13();
		}
		List<string> list_ = new List<string> { "facebook.com/confirmemail", "facebook.com/confirmation", "facebook.com/conf/strongrec/?contact=" };
		if (GClass6.smethod_86(string_16, list_))
		{
			return true;
		}
		List<string> eDA3DB2A = new List<string> { "[name=\"c\"]" };
		if (D817272A(0.0, eDA3DB2A) != "")
		{
			return true;
		}
		return false;
	}

	public bool C892B1B0()
	{
		string text = method_13();
		List<string> list_ = new List<string> { "facebook.com/checkpoint/828281030927956", "facebook.com/checkpoint/1501092823525282", "facebook.com/checkpoint/465803052217681", "facebook.com/checkpoint/588324129567771", "facebook.com/x/checkpoint/", "facebook.com/checkpoint/block" };
		if (GClass6.smethod_86(text, list_))
		{
			return true;
		}
		if (text.Contains("facebook.com/nt/screen/?params=") && text.Contains("checkpoint"))
		{
			return true;
		}
		string fCAB60BC = method_5();
		List<string> list_2 = new List<string> { "verification_method", "send_code", "/checkpoint/dyi", "facebook.com/communitystandards/", "help/121104481304395", "help/166863010078512", "help/117450615006715", "checkpoint/1501092823525282", "checkpoint/828281030927956", "name=\"code_1\"" };
		if (GClass6.smethod_86(fCAB60BC, list_2))
		{
			return true;
		}
		List<string> eDA3DB2A = new List<string> { "[name=\"verification_method\"]", "[name=\"submit[Yes]\"]", "[name=\"send_code\"]", "[href*=\"facebook.com/communitystandards/\"]", "[name=\"code_1\"]", "[action=\"/login/checkpoint/\"] [name=\"contact_index\"]" };
		if (D817272A(0.0, eDA3DB2A) != "")
		{
			return true;
		}
		return false;
	}

	public bool method_121()
	{
		try
		{
			if (C3250D05() == 2 && method_28("[href^=\"/a/preferences.php?fast_switch_site\"]"))
			{
				DA3199A8(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
			}
			if (C892B1B0())
			{
				return false;
			}
			if (D817272A(0.0, new List<string> { "[action^=\"/login/\"]", "[name=\"email\"]", "[name=\"pass\"]" }) != "")
			{
				return false;
			}
			string fCAB60BC = method_13();
			List<string> list_ = new List<string> { "facebook.com/home.php" };
			if (GClass6.smethod_86(fCAB60BC, list_))
			{
				return true;
			}
			string fCAB60BC2 = method_5();
			List<string> list_2 = new List<string> { "/friends/", "/logout.php?button_location=settings&amp;button_name=logout", "\"is_checkpointed\":false" };
			if (GClass6.smethod_86(fCAB60BC2, list_2))
			{
				return true;
			}
			List<string> eDA3DB2A = new List<string> { "a[href*=\"/friends/\"]", "[action=\"/logout.php?button_location=settings&button_name=logout\"]" };
			if (D817272A(0.0, eDA3DB2A) != "")
			{
				return true;
			}
			if (method_28("[name=\"email\"]") && method_28("[name=\"pass\"]"))
			{
				return false;
			}
			return A122683C();
		}
		catch (Exception)
		{
		}
		return false;
	}

	public int method_122(bool bool_9 = false)
	{
		int int_ = 0;
		D52D062C(bool_9, ref int_);
		if (int_ == 0)
		{
			switch (GEnum2_0)
			{
			case GEnum2.const_1:
				int_ = -2;
				break;
			case GEnum2.AEBDAE01:
			{
				string e0A7B19D = "https://www.facebook.com/";
				if (GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin") == 0)
				{
					e0A7B19D = "https://m.facebook.com/";
				}
				else if (GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin") == 2)
				{
					e0A7B19D = "https://mbasic.facebook.com";
				}
				string text = method_123(-1, e0A7B19D);
				if (text == "1")
				{
					GEnum2_0 = GEnum2.const_0;
					int_ = 1;
				}
				else
				{
					int_ = 2;
				}
				break;
			}
			case GEnum2.E0B2481F:
				int_ = -1;
				break;
			case GEnum2.A63A5505:
				int_ = -3;
				break;
			}
		}
		return int_;
	}

	public string method_123(int int_8 = -1, string E0A7B19D = "https://mobile.facebook.com")
	{
		bool flag = GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin") == 3;
		string e2804A = this.string_3;
		if (int_8 == -1)
		{
			int_8 = GClass21.smethod_0("configInteractGeneral").method_4("typeLogin");
		}
		if (!bool_8)
		{
			string result = "";
			switch (int_8)
			{
			case 0:
				if (this.string_3.Trim() == "" || string_4.Trim() == "")
				{
					if (this.string_3.Trim() == "")
					{
						result = GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y UID!");
					}
					else if (string_4.Trim() == "")
					{
						result = GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y Pass!");
					}
					return result;
				}
				e2804A = this.string_3;
				break;
			case 1:
				if (string_6.Trim() == "" || string_4.Trim() == "")
				{
					if (string_6.Trim() == "")
					{
						result = GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y Email!");
					}
					else if (string_4.Trim() == "")
					{
						result = GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y Pass!");
					}
					return result;
				}
				e2804A = string_6;
				break;
			case 2:
			case 3:
				if (string_5.Trim() == "")
				{
					return GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y Cookie!");
				}
				method_14(E0A7B19D);
				B524A80C(string_5);
				F49F5326();
				return D2B02E36().ToString();
			}
		}
		bool flag2 = GClass21.smethod_0("configInteractGeneral").method_5("ckbDontSaveBrowser");
		string text = method_13();
		if (text.Contains("1501092823525282") || text.Contains("828281030927956") || (text.Contains("facebook.com/nt/screen/?params=") && text.Contains("checkpoint")))
		{
			return "2";
		}
		bool flag3 = false;
		int tickCount = Environment.TickCount;
		int num = 120;
		try
		{
			if (C3250D05() != C3250D05(E0A7B19D))
			{
				method_14(E0A7B19D);
			}
			while (true)
			{
				IL_20ab:
				if (!method_28("[name='email']") || !method_28("[name='pass']") || !method_28("[name='login'],#loginbutton,div[role=\"button\"]:not([aria-label])") || method_28("[data-cookiebanner=\"accept_button\"]"))
				{
					if (method_13().Contains("facebook.com/user_cookie_prompt"))
					{
						method_14("https://mobile.facebook.com/");
					}
					if (method_28("[name=\"accept_only_essential\"][value=\"0\"]"))
					{
						F51C9FAA("[name=\"accept_only_essential\"][value=\"0\"]");
					}
					method_16("document.querySelector('[name=\"primary_consent_button\"]').click()");
					method_16("document.querySelector('[data-cookiebanner=\"accept_button\"]').click()");
					method_16("document.querySelectorAll('[data-testid=\"cookie-policy-manage-dialog-accept-button\"]')[1].click()");
					if (!method_28("[name=\"pass\"]"))
					{
						method_14(E0A7B19D + "/login");
						method_16("document.querySelector('[data-cookiebanner=\"accept_button\"]').click()");
						method_16("document.querySelectorAll('[data-testid=\"cookie-policy-manage-dialog-accept-button\"]')[1].click()");
					}
				}
				if (C3250D05() == 1)
				{
					if (D70C0BB0(0, new string[2] { "[data-userid] [name=\"login\"]", "[data-userid]" }) && method_28("[role=\"dialog\"] [name=\"pass\"]", 5.0))
					{
						method_40(1.0);
						method_25("[role=\"dialog\"] [name=\"pass\"]", string_4, 0.1);
						method_40(1.0);
						FB967934("[role=\"dialog\"] [name=\"login\"]");
					}
				}
				else if (!method_28("[name='email']") || !method_28("[name='pass']") || !method_28("[name='login']"))
				{
					if (D70C0BB0(0, new string[2] { "[data-sigil=\"login_profile_form\"] div[role=\"button\"]", "[action*=\"/login/device-based/\"] [type=\"submit\"]" }))
					{
						if (D817272A(5.0, new List<string> { "[name=\"pass\"]", "#approvals_code" }) == "[name=\"pass\"]")
						{
							method_40(1.0);
							method_25("[name=\"pass\"]", string_4, 0.1);
							method_40(1.0);
							method_23("[name=\"pass\"]");
						}
					}
					else if (C3250D05() > 1 && method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]", 4.0))
					{
						F51C9FAA("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
					}
				}
				if (method_28("[name='email']") && method_28("[name='pass']") && method_28("[name='login'],#loginbutton,div[role=\"button\"]:not([aria-label])"))
				{
					flag3 = true;
					string text2 = method_13();
					B6806203("[name='email']");
					method_25("[name='email']", e2804A, 0.1);
					method_40(1.0);
					B6806203("[name='pass']");
					method_25("[name='pass']", string_4, 0.1);
					method_40(1.0);
					F51C9FAA("[name='login'],#loginbutton,div[role=\"button\"]:not([aria-label])");
					method_40(2.0);
					for (int i = 0; i < 10; i++)
					{
						if (method_13() != text2)
						{
							break;
						}
						if (C1A4FA34("[name=\"pass\"]") == "")
						{
							break;
						}
						method_40(2.0);
					}
				}
				int num2 = 0;
				int num3 = 5;
				int num4 = 0;
				int num5 = 2;
				int num6 = 0;
				int num7 = 2;
				int num8 = 0;
				for (; !method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000; method_40(2.0))
				{
					string text3 = D817272A(0.0, new List<string>
					{
						"[name=\"login\"],[name=\"email\"],[name=\"pass\"]", "#loginbutton", "[name=\"approvals_code\"]", "[name=\"verification_method\"]", "#checkpointSubmitButton", "#qf_skip_dialog_skip_link", "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]", "[name=\"n\"]", "[name=\"reset_action\"]", "#checkpointBottomBar",
						"[name=\"primary_consent_button\"]", "#identify_search_text_input", "[action*=\"/login/device-based/update-nonce/\"]", "[href^=\"/a/nux/wizard/nav.php\"]", "[data-testid=\"yes_continue_button\"]", "[action^=\"/login/account_recovery/name_search/\"]", "[action^=\"/ajax/recover/initiate/?recover_method=send_email&selected_cuid\"]", "[src*=\"facebook.com/captcha/tfbimage\"]", "[data-utime] .timestampContent"
					});
					string text4 = text3;
					string text5 = text4;
					uint num9 = Class145.AE114F16(text5);
					if (num9 <= 1971552943)
					{
						switch (num9)
						{
						case 274197922u:
							if (text5 == "[action*=\"/login/device-based/update-nonce/\"]")
							{
								F51C9FAA("[action*=\"/login/device-based/update-nonce/\"] [type=\"submit\"]");
								continue;
							}
							break;
						case 14632705u:
							if (!(text5 == "[action^=\"/ajax/recover/initiate/?recover_method=send_email&selected_cuid\"]"))
							{
								break;
							}
							return "5";
						case 657175336u:
							if (!(text5 == "[src*=\"facebook.com/captcha/tfbimage\"]"))
							{
								break;
							}
							if (!method_13().Contains("facebook.com/checkpoint/1501092823525282/") && !method_13().Contains("checkpoint/828281030927956"))
							{
								string string_ = "input[type^=\"text\"]";
								if (C1A4FA34(string_) != "")
								{
									F49F5326();
									continue;
								}
								int a420882F = GClass21.smethod_0("configCheckpoint").method_4("typeCaptcha");
								string text8 = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_" + a420882F);
								if (!(text8 == "") || EFB30E90.D83C5C1A(GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4")))
								{
									string value = Regex.Match(method_5(), "src=\"(https://(?:[a-z]+)\\.facebook\\.com/captcha/tfbimage.*?)\"").Groups[1].Value;
									if (!(value == ""))
									{
										string text9 = GClass6.AF8E4724(method_35(), value);
										if (text9 == "")
										{
											F49F5326();
											continue;
										}
										string text10 = GClass2.smethod_0(a420882F, text8, text9);
										if (text10 == "")
										{
											F49F5326();
											continue;
										}
										D4AB1315(string_, text10);
										method_40(1.0);
										D70C0BB0(0, new string[2] { "[role=\"button\"]>[role=\"none\"]", "[role=\"button\"]>[style*=\"justify-content\"]" });
										method_40(3.0);
										D38FD12D("[aria-label$=\"...\"]", 30);
										continue;
									}
									return "captcha";
								}
								return "captcha";
							}
							return "2";
						case 426848336u:
							if (!(text5 == "#checkpointSubmitButton"))
							{
								break;
							}
							if (method_28("[name=\"checkpointU2Fauth\"]"))
							{
								method_14("https://www.facebook.com/checkpoint/?next&no_fido=true");
								continue;
							}
							if (!(D817272A(0.0, new List<string> { "#SupportFormRow\\\\.382907505152522", "[href=\"/help/117450615006715\"]" }) != ""))
							{
								num2++;
								if (num2 < num3)
								{
									if (method_28("[value=\"dont_save\"]") && flag2)
									{
										F51C9FAA("[value=\"dont_save\"]");
									}
									string text6 = "";
									if (method_28("[name=\"password_new\"]"))
									{
										text6 = GClass6.smethod_75();
										D4AB1315("[name=\"password_new\"]", text6);
										method_40(1.0);
										D4AB1315("[name=\"password_confirm\"]", text6);
										method_40(1.0);
									}
									if (method_28("[name=\"submit[Confirm identity another way]\"]"))
									{
										F51C9FAA("[name=\"submit[Confirm identity another way]\"]");
									}
									else if (method_28("#checkpointSubmitButton>input"))
									{
										FB967934("#checkpointSubmitButton>input");
									}
									else if (method_28("button[name=\"submit[Done]\"]"))
									{
										FB967934("button[name=\"submit[Done]\"]");
									}
									else if (method_28("button[name=\"submit[Delete]\"]"))
									{
										FB967934("button[name=\"submit[Delete]\"]");
									}
									else if (method_28("#checkpointSubmitButton>button"))
									{
										if (!method_28("[action=\"/login/checkpoint/\"]") || !method_28("[name=\"send_code\"]"))
										{
										}
										FB967934("#checkpointSubmitButton>button");
										method_40(2.0);
										D38FD12D("#checkpointSubmitButton>button [role=\"progressbar\"]", 30);
									}
									else
									{
										if (method_28("button[name=\"submit[This was me]\"]"))
										{
											num2--;
											num4++;
											if (num4 <= num5)
											{
												F51C9FAA("button[name=\"submit[This was me]\"]");
											}
											else
											{
												F51C9FAA("button[name=\"submit[This wasn't me]\"]");
											}
										}
										else
										{
											FB967934("#checkpointSubmitButton");
										}
										method_40(2.0);
										D38FD12D("#checkpointSubmitButton[disabled]", 30);
									}
									method_40(1.0);
									if (!method_13().Contains("facebook.com/secured_action/block/") && text6 != "")
									{
										fMain.fMain_0.method_129(this.string_2, "pass", int_2, "cPassword", text6);
										String_3 = text6;
									}
									continue;
								}
								return "2";
							}
							return "2";
						case 1060476925u:
							if (!(text5 == "[name=\"n\"]"))
							{
								break;
							}
							return "5";
						case 1047558992u:
							if (!(text5 == "#checkpointBottomBar"))
							{
								break;
							}
							if (num6 <= 1)
							{
								if (!(D817272A(0.0, new List<string> { "[name=\"verification_method\"]", "[name=\"submit[Yes]\"]", "[name=\"send_code\"]", "#captcha_response", "[href=\"https://www.facebook.com/communitystandards/\"]" }) != "") && !GClass6.smethod_86(method_5(), new List<string> { "/checkpoint/dyi", "https://www.facebook.com/communitystandards/", "help/121104481304395", "checkpoint/828281030927956" }))
								{
									text3 = D817272A(0.0, new List<string> { "button#checkpointSubmitButton", "#checkpointSubmitButton [type=\"submit\"]" });
									if (num8 < 10)
									{
										if (method_28("[value=\"dont_save\"]") && flag2)
										{
											F51C9FAA("[value=\"dont_save\"]");
										}
										num8++;
										if (text3 == "button#checkpointSubmitButton")
										{
											F51C9FAA(text3);
										}
										else
										{
											D70C0BB0(0, new string[3] { "#checkpointSubmitButton [type=\"submit\"]", "[name=\"submit[Get Started]\"]", "#checkpointBottomBar [name=\"submit[Continue]\"]" });
											method_40(2.0);
											D38FD12D("#hcs_prog_o>#hcs_prog_i[style]", 60);
										}
										method_40(1.0);
										continue;
									}
									return "2";
								}
								return "2";
							}
							return "6";
						case 1971552943u:
							if (text5 == "[name=\"primary_consent_button\"]")
							{
								int num10 = F9AC8B01("[name=\"primary_consent_button\"]");
								F51C9FAA("[name=\"primary_consent_button\"]|" + (num10 - 1));
								continue;
							}
							break;
						case 1679731735u:
							if (text5 == "[data-utime] .timestampContent")
							{
								string text7 = B2906888(".uiInterstitialContent>p:has([data-utime] .timestampContent)");
								if (!(text7 != ""))
								{
									continue;
								}
								return text7;
							}
							break;
						case 1563265681u:
							if (text5 == "#qf_skip_dialog_skip_link")
							{
								if (!method_17("#qf_skip_dialog_skip_link"))
								{
									method_16("document.getElementById('qf_skip_dialog_skip_link').click()");
								}
								method_40(2.0);
								continue;
							}
							break;
						}
					}
					else if (num9 <= 2617566843u)
					{
						switch (num9)
						{
						case 2077551060u:
							if (text5 == "[action^=\"/login/account_recovery/name_search/\"]")
							{
								D4AB1315(text3 + " [name=\"pass\"]", string_4);
								method_40(1.0);
								F51C9FAA("[data-testid=\"conf_login_button\"]");
								continue;
							}
							break;
						case 2023020616u:
							if (!(text5 == "#identify_search_text_input"))
							{
								break;
							}
							goto IL_203a;
						case 2617566843u:
							if (text5 == "[href^=\"/a/nux/wizard/nav.php\"]")
							{
								F51C9FAA(text3);
								method_40(2.0);
								continue;
							}
							break;
						case 2433247304u:
							if (text5 == "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]")
							{
								F51C9FAA("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
								method_40(2.0);
								continue;
							}
							break;
						case 2427656247u:
							if (!(text5 == "[name=\"approvals_code\"]"))
							{
								break;
							}
							if (!(B3AB9F0D == ""))
							{
								if (num6 < num7)
								{
									if (flag)
									{
										method_14(method_13().Replace("www.face", "m.face"));
										for (int j = 0; j < 10; j++)
										{
											if (method_28("[name=\"approvals_code\"]"))
											{
												break;
											}
											if (method_3())
											{
												break;
											}
											if (method_4())
											{
												break;
											}
											method_40(1.0);
										}
									}
									string text11 = GClass6.smethod_62(B3AB9F0D.Replace(" ", "").Replace("\n", "").Trim());
									if (!(text11 == ""))
									{
										num6++;
										B6806203("[name='approvals_code']");
										D4AB1315("[name='approvals_code']", text11);
										method_40(1.0);
										method_23("[name='approvals_code']");
										method_40(1.0);
										continue;
									}
									return "6";
								}
								return "6";
							}
							return "3";
						}
					}
					else if (num9 <= 2833087881u)
					{
						if (num9 != 2739289613u)
						{
							if (num9 == 2833087881u && text5 == "[name=\"login\"],[name=\"email\"],[name=\"pass\"]")
							{
								goto IL_11b2;
							}
						}
						else if (text5 == "[name=\"reset_action\"]")
						{
							goto IL_11b2;
						}
					}
					else
					{
						switch (num9)
						{
						case 4094933479u:
						{
							if (!(text5 == "#loginbutton"))
							{
								break;
							}
							string text12 = method_13();
							if (method_28("[name='email']"))
							{
								B6806203("[name='email']");
								method_25("[name='email']", e2804A, 0.1);
								method_40(1.0);
							}
							if (method_28("[name='pass']"))
							{
								B6806203("[name='pass']");
								method_25("[name='pass']", string_4, 0.1);
								method_40(1.0);
							}
							F51C9FAA(text3);
							method_40(2.0);
							for (int k = 0; k < 10; k++)
							{
								if (method_13() != text12)
								{
									break;
								}
								if (C1A4FA34("[name=\"pass\"]") == "")
								{
									break;
								}
								if (method_3())
								{
									break;
								}
								if (method_4())
								{
									break;
								}
								method_40(2.0);
							}
							continue;
						}
						case 3529631106u:
							if (text5 == "[data-testid=\"yes_continue_button\"]")
							{
								F51C9FAA(text3);
								continue;
							}
							break;
						case 3098163882u:
							if (text5 == "[name=\"verification_method\"]")
							{
								return "2";
							}
							break;
						}
					}
					goto IL_16b8;
					IL_16b8:
					text = method_13();
					if (text.Contains("?rcs="))
					{
						if (method_28("[aria-label=\"Remove profiles from this browser\"]") && method_28("[aria-label=\"Continue\"]") && method_28("[aria-label=\"Use another profile\"]"))
						{
							F51C9FAA("[aria-label=\"Continue\"]");
							continue;
						}
						text += "&locale=en_US";
						method_14(text);
						continue;
					}
					if (!text.Contains("facebook.com/secured_action/block/"))
					{
						if (!text.Contains("checkpoint/disabled"))
						{
							if (text.Contains("facebook.com/checkpoint/465803052217681"))
							{
								if (C3250D05() == 1)
								{
									method_48();
									bool flag4 = C501A488();
									method_49();
									if (flag4)
									{
										continue;
									}
									return "2";
								}
								return "2";
							}
							if (text.Contains("facebook.com/checkpoint/588324129567771"))
							{
								if (C3250D05() == 1)
								{
									method_48();
									bool flag5 = method_125();
									method_49();
									if (flag5)
									{
										continue;
									}
									return "2";
								}
								return "2";
							}
							if (text.Contains("facebook.com/two_step_verification/two_factor/"))
							{
								string string_2 = "input[type=\"text\"]";
								if (method_28(string_2))
								{
									if (B3AB9F0D == "")
									{
										return "3";
									}
									if (num6 >= num7)
									{
										return "6";
									}
									string text13 = GClass6.smethod_62(B3AB9F0D.Replace(" ", "").Replace("\n", "").Trim());
									if (text13 == "")
									{
										return "6";
									}
									num6++;
									method_27(string_2);
									D4AB1315(string_2, text13);
									method_40(1.0);
									method_23(string_2);
									method_40(3.0);
									D38FD12D("svg[aria-label$=\"...\"]", 30);
								}
								else if (method_28("[role=\"dialog\"]"))
								{
									method_19("//label[not(.//*[contains(text(),\"*\")])]//input[@type=\"radio\"][@aria-checked=\"false\"]");
									method_40(1.0);
									method_19("[role=\"dialog\"] [role=\"button\"]|" + (F9AC8B01("[role=\"dialog\"] [role=\"button\"]") - 1));
								}
								else
								{
									method_19("[role=\"button\"]");
								}
								continue;
							}
							if (text.Contains("facebook.com/auth_platform/"))
							{
								if (C3250D05() == 1)
								{
									method_48();
									bool flag6 = method_124();
									method_49();
									if (flag6)
									{
										tickCount = Environment.TickCount;
										continue;
									}
									return "2";
								}
								return "2";
							}
							if (text.Contains("facebook.com/two_factor/remember_browser/"))
							{
								if (method_28("[role=\"dialog\"] [role=\"button\"][aria-label=\"[object Object]\"]"))
								{
									method_19("[role=\"dialog\"] [role=\"button\"][aria-label=\"[object Object]\"]");
									method_40(2.0);
								}
								else if (method_28("[role=\"dialog\"] [aria-label]"))
								{
									F51C9FAA("[role=\"dialog\"] [role=\"button\"]");
									method_40(2.0);
								}
								else
								{
									method_16("HTMLInputElement.prototype.click = function() { if(this.type !== 'file') HTMLElement.prototype.click.call(this); };");
									method_19("div[role=\"button\"]|" + (F9AC8B01("div[role=\"button\"]") - 2));
								}
								continue;
							}
							if (!text.Contains("facebook.com/checkpoint/1501092823525282/") && !text.Contains("checkpoint/828281030927956"))
							{
								if (text.Contains("facebook.com/user_cookie_prompt"))
								{
									method_14("https://mobile.facebook.com/");
									continue;
								}
								if (text.Contains("facebook.com/two_step_verification/authentication/"))
								{
									if (C3250D05(text) == 2)
									{
										string string_3 = "input[data-bloks-name=\"bk.components.TextInput\"]";
										if (method_28(string_3))
										{
											if (B3AB9F0D == "")
											{
												return "3";
											}
											if (num6 >= num7)
											{
												return "6";
											}
											string text14 = GClass6.smethod_62(B3AB9F0D.Replace(" ", "").Replace("\n", "").Trim());
											if (text14 == "")
											{
												return "6";
											}
											num6++;
											method_27(string_3);
											D4AB1315(string_3, text14);
											method_40(1.0);
											F51C9FAA("[role=\"button\"]>[style*=\"justify-content\"]");
											method_40(3.0);
											D38FD12D("[aria-label$=\"...\"]", 30);
										}
										else
										{
											method_14("https://m.facebook.com/");
											flag3 = false;
										}
									}
									else if (D817272A(0.0, new List<string> { "#arkose-captcha", "#captcha-recaptcha" }) != "")
									{
										return "captcha";
									}
									continue;
								}
								if (!method_120(text))
								{
									if (!text.Contains("facebook.com/nt/screen/?params=%7B%22token") && !(D817272A(0.0, new List<string> { "[name=\"verification_method\"]", "[name=\"submit[Yes]\"]", "[name=\"send_code\"]", "#captcha_response", "[href=\"https://www.facebook.com/communitystandards/\"]" }) != "") && !GClass6.smethod_86(method_5(), new List<string> { "/checkpoint/dyi", "https://www.facebook.com/communitystandards/", "help/121104481304395" }))
									{
										if (!(D817272A(0.0, new List<string> { "[href=\"/help/103873106370583\"]", "[href=\"/help/121104481304395\"]" }) != ""))
										{
											if (!method_94())
											{
												if (C3250D05(text) == 1 && text.Contains(".facebook.com/privacy/consent/"))
												{
													F13711BD();
												}
												else
												{
													if (C902C933())
													{
														continue;
													}
													string text15 = method_16("async function checkCookie(){try{let a=await fetch(\"https://www.facebook.com/me\"),b=\"0|0\";if(a.ok){if(a.url.includes(\"checkpoint\"))b=\"0|1\";else if(a.url.includes(\"com/?refsrc\")||\"https://www.facebook.com/\"==a.url)b=\"0|2\";else{let d=await a.text();if(d.includes(\"/photos/change/profile_picture\"))b=\"1|1\";else{let e=d.match(/\"USER_ID\"\\:\"([0-9]{0,})\"/)[1],f=document.cookie.match(/c_user\\=([0-9]{0,})/)[1];e==f&&(b=\"1|1\")}}}return b}catch{}}var c=await checkCookie(); return c") ?? "";
													if (text15.ToString().StartsWith("0|"))
													{
														return "2";
													}
													if (method_28("[href=\"/\"]") && text.Contains("facebook.com/privacy/consent_framework/prompt/"))
													{
														method_14("https://www.facebook.com/");
														continue;
													}
													if (method_121())
													{
														return "1";
													}
													if (C3250D05(text) == 2)
													{
														if (text.StartsWith("https://mobile.facebook.com/zero/policy/optin"))
														{
															method_40(1.0);
															method_16("document.querySelector('a[data-sigil=\"touchable\"]').click()");
															method_40(3.0);
															if (method_28("button[data-sigil=\"touchable\"]", 10.0))
															{
																method_40(1.0);
																method_16("document.querySelector('button[data-sigil=\"touchable\"]').click()");
																method_40(3.0);
															}
														}
														if (Convert.ToBoolean(method_16("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
														{
															for (int l = 0; l < 5; l++)
															{
																GClass6.smethod_47(2.0);
																if (!Convert.ToBoolean(method_16("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
																{
																	break;
																}
															}
															for (int m = 0; m < 5; m++)
															{
																GClass6.smethod_47(2.0);
																if (!Convert.ToBoolean(method_16("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('consent/basic/log')){x[i].click();break;check='true'}} return check")))
																{
																	break;
																}
															}
															if (method_28("[href=\"/home.php\"]"))
															{
																F51C9FAA("[href=\"/home.php\"]");
															}
														}
														if (text.Contains("facebook.com/legal_consent"))
														{
															method_16("document.querySelector('button').click()");
															method_40(1.0);
															method_16("document.querySelectorAll('button')[1].click()");
															method_40(1.0);
															method_16("document.querySelector('button').click()");
															method_40(1.0);
															method_16("document.querySelectorAll('button')[1].click()");
															method_40(1.0);
														}
														if (text.Contains("facebook.com/si/actor_experience/actor_gateway"))
														{
															F51C9FAA("[data-sigil=\"touchable\"]");
															method_40(1.0);
														}
														if (method_28("button[value=\"OK\"]"))
														{
															F51C9FAA("button[value=\"OK\"]");
															method_40(1.0);
														}
														if (method_28("[data-store-id=\"2\"]>span"))
														{
															F51C9FAA("[data-store-id=\"2\"]>span");
															method_40(1.0);
														}
														if (method_28("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span"))
														{
															F51C9FAA("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span");
															method_40(3.0);
														}
													}
													else
													{
														if (!text.StartsWith("https://www.facebook.com/legal_consent"))
														{
															continue;
														}
														for (int n = 0; n < 5; n++)
														{
															if (!method_28("button"))
															{
																break;
															}
															FB967934("button");
															method_40(1.0);
														}
													}
												}
												continue;
											}
											return "9";
										}
										return "vhh";
									}
									return "2";
								}
								return "8";
							}
							return "2";
						}
						return "vhh";
					}
					return "21";
					IL_203a:
					method_14("https://www.facebook.com/login");
					method_40(1.0);
					E0A7B19D = "https://www.facebook.com";
					goto IL_20ab;
					IL_11b2:
					if (!method_13().Contains("facebook.com/auth_platform/"))
					{
						if (num6 == 0 && num8 == 0)
						{
							if (!flag3 || method_13().Contains("facebook.com/login/web/?email="))
							{
								flag3 = true;
								method_56();
								if (method_28("[name='email']"))
								{
									B6806203("[name='email']");
									method_25("[name='email']", e2804A, 0.1);
									method_40(1.0);
								}
								if (method_28("[name='pass']"))
								{
									B6806203("[name='pass']");
									method_25("[name='pass']", string_4, 0.1);
									method_40(1.0);
								}
								string e99D3A = D817272A(0.0, new List<string> { "#aymh_password_entry_view [role=\"button\"]:not([aria-label])", "[name=\"login\"]", "#loginbutton", "[aria-label=\"Log in\"]", "div[role=\"button\"]:not([aria-label])" });
								E4A9D981(e99D3A);
								method_40(2.0);
								for (int num11 = 0; num11 < 10; num11++)
								{
									if (C497E611(0))
									{
										break;
									}
									if (C1A4FA34("[name=\"pass\"]") == "")
									{
										break;
									}
									if (method_28("[href*=\"/login/identify/\"]"))
									{
										break;
									}
									method_40(2.0);
								}
								continue;
							}
							string text16 = "";
							switch (C3250D05())
							{
							case 2:
							case 3:
								text16 = method_16("var out='';var x=document.querySelector('#login_error');if(x!=null) out=x.innerText;return out;").ToString();
								break;
							case 1:
								text16 = B2906888("#error_box").Replace("\r\n", "\n");
								text16 = ((text16.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).Count() > 1) ? text16.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim() : text16);
								break;
							}
							if (text16 != "")
							{
								return text16;
							}
							if (method_28("[href*=\"/login/identify/\"]"))
							{
								return "4";
							}
							if (method_28("#account_recovery_initiate_view_label"))
							{
								return "5";
							}
							if (C3250D05() == 1 || C3250D05() == 3)
							{
								if (method_28("[name=\"email\"]") && C1A4FA34("[name=\"email\"]") == "")
								{
									return "4";
								}
								if (method_28("[name=\"pass\"]") && C1A4FA34("[name=\"pass\"]") == "")
								{
									return "5";
								}
							}
						}
						else
						{
							if (C1A4FA34("[name=\"email\"]") == "")
							{
								return "0";
							}
							if (method_28("#checkpointButtonGotoNewsFeed"))
							{
								F51C9FAA("#checkpointButtonGotoNewsFeed");
							}
						}
						continue;
					}
					goto IL_16b8;
				}
				break;
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(this, exception_, "Error Login Uid Pass");
		}
		return "0";
	}

	public bool C501A488()
	{
		int num = 0;
		int num2 = 3;
		string text = "";
		bool result = false;
		int tickCount = Environment.TickCount;
		int num3 = 120;
		string text2 = GClass6.A9AC3093("CmZ1bmN0aW9uIGdldEVtYWlscyh0ZXh0KSB7CiAgICB2YXIgYXJyRW1haWxzID0gdGV4dC5tYXRjaCgvXGJbYS16QS1aMC05Kl0rQFthLXpBLVowLTkqLi1dK1wuW2EtekEtWl17Mix9XGIvZykgfHwgW107CiAgICBpZiAoYXJyRW1haWxzLmxlbmd0aCA9PT0gMCkKICAgICAgICBhcnJFbWFpbHMgPSB0ZXh0Lm1hdGNoKC9cYlthLXpBLVpdXCorKFthLXpBLVowLTkuXyUrLV0rKT9AW0EtWmEtejAtOS4tXStcLltBLVp8YS16XXsyLH1cYi9nKSB8fCBbXTsKICAgIGFyckVtYWlscyA9IGFyckVtYWlscy5maWx0ZXIoKGl0ZW0sIGluZGV4KSA9PiBhcnJFbWFpbHMuaW5kZXhPZihpdGVtKSA9PT0gaW5kZXgpOwogICAgcmV0dXJuIGFyckVtYWlsczsKfQoKCmZ1bmN0aW9uIGNvbXBhcmVFbWFpbHMoZW1haWwsIGFyckVtYWlscykgewogICAgZm9yICh2YXIgaiA9IDA7IGogPCBhcnJFbWFpbHMubGVuZ3RoOyBqKyspIHsKICAgICAgICB2YXIgdGVtcCA9IGFyckVtYWlsc1tqXTsKICAgICAgICBpZiAoZW1haWwuc3Vic3RyaW5nKGVtYWlsLmluZGV4T2YoJ0AnKSAtIDEsIGVtYWlsLmluZGV4T2YoJ0AnKSArIDEpID09PSB0ZW1wLnN1YnN0cmluZyh0ZW1wLmluZGV4T2YoJ0AnKSAtIDEsIHRlbXAuaW5kZXhPZignQCcpICsgMSkpIHsKICAgICAgICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAgfQogICAgfQogICAgcmV0dXJuIGZhbHNlOwp9Ow==");
		while (method_13().Contains("facebook.com/checkpoint/465803052217681"))
		{
			string text3 = D817272A(0.0, new List<string> { "form input[type=\"text\"]", "[role=\"dialog\"] div>label", "[role=\"button\"]>[role=\"none\"]" });
			switch (text3)
			{
			case "form input[type=\"text\"]":
				if (C1A4FA34(text3) != "" && !method_28("form div span"))
				{
					break;
				}
				if (!("false" == method_16(text2 + ";var email = \"" + string_6.ToLower() + "\"; var isSuccess = false; var arrEmails = getEmails(document.documentElement.innerText); for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { isSuccess = true; break; }}; return isSuccess;").ToString().ToLower()))
				{
					method_40(3.0);
					num++;
					if (num < num2)
					{
						string text4 = F2AFC01F.GetOtpFromEmail(1, string_6, string_7, C13C829A, 60, "", text);
						if (!(text4 == "fail"))
						{
							if (text4 == "")
							{
								E4A9D981("span div[role=\"button\"]");
							}
							else if (GClass6.A634CC94(text4))
							{
								text = text4;
								if (C1A4FA34(text3) != "")
								{
									F51C9FAA(text3);
									F51C9FAA("//form//input[@type=\"text\"]/parent::*//*[@role=\"button\"]");
								}
								D4AB1315(text3, text4);
								method_23(text3);
								result = true;
							}
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			case "[role=\"dialog\"] div>label":
				if (!(string_6 == ""))
				{
					if (!("false" == method_16(text2 + "; var isSuccess = false; var email = \"" + string_6 + "\"; var labels = document.querySelectorAll('[role=\"dialog\"] div>label'); for (let i = 0; i < labels.length; i++) { var e = labels[i]; var text = e.innerText; if (!text.includes('@')) continue; var arrEmails = getEmails(text); if (arrEmails.length === 0) continue; for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { e.click(); isSuccess = true; break; } } if (isSuccess) break; } return isSuccess;").ToString().ToLower()))
					{
						text = F2AFC01F.GetOtpFromEmail(1, string_6, string_7, C13C829A, 0, "", "");
						if (!(text == "fail"))
						{
							FB967934("[role=\"dialog\"] [role=\"none\"]>[role=\"none\"]");
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			case "[role=\"button\"]>[role=\"none\"]":
				F51C9FAA(text3);
				break;
			}
			if (Environment.TickCount - tickCount > num3 * 1000)
			{
				break;
			}
			method_40(1.0);
		}
		return result;
	}

	public bool method_124()
	{
		int num = 0;
		int num2 = 3;
		string text = "";
		bool result = false;
		int tickCount = Environment.TickCount;
		int num3 = 300;
		string text2 = GClass6.A9AC3093("CmZ1bmN0aW9uIGdldEVtYWlscyh0ZXh0KSB7CiAgICB2YXIgYXJyRW1haWxzID0gdGV4dC5tYXRjaCgvXGJbYS16QS1aMC05Kl0rQFthLXpBLVowLTkqLi1dK1wuW2EtekEtWl17Mix9XGIvZykgfHwgW107CiAgICBpZiAoYXJyRW1haWxzLmxlbmd0aCA9PT0gMCkKICAgICAgICBhcnJFbWFpbHMgPSB0ZXh0Lm1hdGNoKC9cYlthLXpBLVpdXCorKFthLXpBLVowLTkuXyUrLV0rKT9AW0EtWmEtejAtOS4tXStcLltBLVp8YS16XXsyLH1cYi9nKSB8fCBbXTsKICAgIGFyckVtYWlscyA9IGFyckVtYWlscy5maWx0ZXIoKGl0ZW0sIGluZGV4KSA9PiBhcnJFbWFpbHMuaW5kZXhPZihpdGVtKSA9PT0gaW5kZXgpOwogICAgcmV0dXJuIGFyckVtYWlsczsKfQoKCmZ1bmN0aW9uIGNvbXBhcmVFbWFpbHMoZW1haWwsIGFyckVtYWlscykgewogICAgZm9yICh2YXIgaiA9IDA7IGogPCBhcnJFbWFpbHMubGVuZ3RoOyBqKyspIHsKICAgICAgICB2YXIgdGVtcCA9IGFyckVtYWlsc1tqXTsKICAgICAgICBpZiAoZW1haWwuc3Vic3RyaW5nKGVtYWlsLmluZGV4T2YoJ0AnKSAtIDEsIGVtYWlsLmluZGV4T2YoJ0AnKSArIDEpID09PSB0ZW1wLnN1YnN0cmluZyh0ZW1wLmluZGV4T2YoJ0AnKSAtIDEsIHRlbXAuaW5kZXhPZignQCcpICsgMSkpIHsKICAgICAgICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAgfQogICAgfQogICAgcmV0dXJuIGZhbHNlOwp9Ow==");
		while (method_13().Contains("facebook.com/auth_platform/"))
		{
			string text3 = D817272A(0.0, new List<string> { "//form//input[@type=\"text\"]", "//div/label", "//*[@role=\"button\"]/*[@role=\"none\"]" });
			switch (text3)
			{
			case "//*[@role=\"button\"]/*[@role=\"none\"]":
				E4A9D981("(" + text3 + ")[last()]");
				break;
			case "//div/label":
				if (!(string_6 == ""))
				{
					if (!("false" == method_16(text2 + "; var isSuccess = false; var email = \"" + string_6 + "\"; var labels = document.querySelectorAll('div>label'); for (let i = 0; i < labels.length; i++) { var e = labels[i]; var text = e.innerText; if (!text.includes('@')) continue; var arrEmails = getEmails(text); if (arrEmails.length === 0) continue; for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { e.click(); isSuccess = true; break; } } if (isSuccess) break; } return isSuccess;").ToString().ToLower()))
					{
						text = F2AFC01F.GetOtpFromEmail(1, string_6, string_7, C13C829A, 0, "", "");
						if (!(text == "fail"))
						{
							E4A9D981("(//*[@role=\"button\"]/*[@role=\"none\"])[last()]");
							method_40(2.0);
							method_28("//form//input[@type=\"text\"]", 10.0);
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			case "//form//input[@type=\"text\"]":
				if ((C1A4FA34(text3) != "" && !method_28("form div span")) || method_16(text2 + ";return getEmails(document.documentElement.innerText);").ToString() == "")
				{
					break;
				}
				if (!("false" == method_16(text2 + ";var email = \"" + string_6.ToLower() + "\"; var isSuccess = false; var arrEmails = getEmails(document.documentElement.innerText); for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { isSuccess = true; break; }}; return isSuccess;").ToString().ToLower()))
				{
					method_40(3.0);
					num++;
					if (num < num2)
					{
						string text4 = F2AFC01F.GetOtpFromEmail(1, string_6, string_7, C13C829A, 60, "", text);
						if (!(text4 == "fail"))
						{
							if (text4 == "")
							{
								E4A9D981("span div[role=\"button\"]");
							}
							else if (GClass6.A634CC94(text4))
							{
								text = text4;
								if (C1A4FA34(text3) != "")
								{
									F51C9FAA(text3);
									F51C9FAA("//form//input[@type=\"text\"]/parent::*//*[@role=\"button\"]");
								}
								D4AB1315(text3, text4);
								method_23(text3);
								result = true;
							}
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			if (Environment.TickCount - tickCount > num3 * 1000)
			{
				break;
			}
			method_40(2.0);
		}
		return result;
	}

	public bool method_125()
	{
		return false;
	}

	public int D2B02E36(string string_16 = "https://mobile.facebook.com")
	{
		try
		{
			if (method_3() || method_4())
			{
				return -2;
			}
			if (method_28("#m_login_email,#m_login_password,[name=\"login\"]"))
			{
				return 0;
			}
			if (C892B1B0())
			{
				return 2;
			}
			if (method_94())
			{
				return 9;
			}
			C902C933();
			if (C3250D05() != C3250D05(string_16))
			{
				method_14(string_16);
			}
			if (C3250D05() == 2 && method_28("[href^=\"/a/preferences.php?fast_switch_site\"]"))
			{
				DA3199A8(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
			}
			if (method_120())
			{
				return 8;
			}
			if (method_121())
			{
				return 1;
			}
			string text = method_13();
			if (text.Contains("facebook.com/checkpoint/") || text.Contains("facebook.com/nt/screen/?params=%7B%22token") || text.Contains("facebook.com/x/checkpoint/"))
			{
				return 2;
			}
			if (method_13().Contains("facebook.com/user_cookie_prompt"))
			{
				method_14("https://mobile.facebook.com/");
			}
			switch (C3250D05(string_16))
			{
			case 2:
			{
				for (int i = 0; i < 30; i++)
				{
					if (method_13().Contains("facebook.com/si/actor_experience/actor_gateway/nt/?flow_id="))
					{
						break;
					}
					method_118(D3B54080: true);
					switch (GEnum2_0)
					{
					case GEnum2.const_1:
						return -2;
					case GEnum2.AEBDAE01:
						return 0;
					case GEnum2.E0B2481F:
						return 2;
					case GEnum2.const_4:
						return 1;
					case GEnum2.A63A5505:
						return -3;
					case GEnum2.F2005C17:
						return 3;
					}
					method_55();
					if (method_28("a[href*=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]", 5.0))
					{
						method_16("document.querySelector('a[href*=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]').click()");
						method_40(3.0);
						if (method_28("[action=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button", 10.0))
						{
							method_16("document.querySelector('[action=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button').click()");
							method_40(3.0);
						}
					}
					if (method_13().Contains("facebook.com/zero/optin/write/"))
					{
						method_40(1.0);
						method_16("document.querySelector('[action=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button').click()");
						method_40(3.0);
					}
					if (method_13().Contains("facebook.com/zero/policy/optin"))
					{
						method_40(1.0);
						method_16("document.querySelector('a[data-sigil=\"touchable\"]').click()");
						method_40(3.0);
						if (method_28("button[data-sigil=\"touchable\"]", 10.0))
						{
							method_40(1.0);
							method_16("document.querySelector('button[data-sigil=\"touchable\"]').click()");
							method_40(3.0);
						}
					}
					if (Convert.ToBoolean(method_16("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
					{
						for (int j = 0; j < 5; j++)
						{
							GClass6.smethod_47(2.0);
							if (!Convert.ToBoolean(method_16("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
							{
								break;
							}
						}
						for (int k = 0; k < 5; k++)
						{
							GClass6.smethod_47(2.0);
							if (!Convert.ToBoolean(method_16("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('consent/basic/log')){x[i].click();break;check='true'}} return check")))
							{
								break;
							}
						}
						if (method_28("[href=\"/home.php\"]"))
						{
							F51C9FAA("[href=\"/home.php\"]");
						}
					}
					if (method_13().Contains("facebook.com/si/actor_experience/actor_gateway"))
					{
						F51C9FAA("[data-sigil=\"touchable\"]");
						method_40(1.0);
					}
					if (method_28("button[value=\"OK\"]"))
					{
						F51C9FAA("button[value=\"OK\"]");
						method_40(1.0);
					}
					if (method_28("[data-store-id=\"2\"]>span"))
					{
						F51C9FAA("[data-store-id=\"2\"]>span");
						method_40(1.0);
					}
					if (method_28("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span"))
					{
						F51C9FAA("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span");
						method_40(3.0);
					}
					if (method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
					{
						bool flag = false;
						for (int l = 0; l < 5; l++)
						{
							if (flag)
							{
								break;
							}
							string text2 = D817272A(3.0, new List<string> { "#qf_skip_dialog_skip_link", "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]" });
							string text3 = text2;
							string text4 = text3;
							if (!(text4 == "#qf_skip_dialog_skip_link"))
							{
								if (!(text4 == "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
								{
									flag = true;
									continue;
								}
								F51C9FAA(text2);
								method_40(2.0);
							}
							else
							{
								FB967934(text2);
								method_40(1.0);
							}
						}
					}
					F51C9FAA("[name=\"primary_consent_button\"]");
					method_40(2.0);
					if (method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
					{
						F51C9FAA("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
						if (method_28("#qf_skip_dialog_skip_link", 10.0) && !method_17("#qf_skip_dialog_skip_link"))
						{
							method_16("document.getElementById('qf_skip_dialog_skip_link').click()");
						}
					}
				}
				break;
			}
			case 1:
			{
				if (!method_13().StartsWith("https://www.facebook.com/legal_consent"))
				{
					break;
				}
				for (int m = 0; m < 5; m++)
				{
					if (!method_28("button"))
					{
						break;
					}
					FB967934("button");
					method_40(1.0);
				}
				break;
			}
			case 3:
				if (method_28("[name=\"accept_only_essential\"][value=\"0\"]"))
				{
					F51C9FAA("[name=\"accept_only_essential\"][value=\"0\"]");
				}
				break;
			}
			method_118(D3B54080: true);
			switch (GEnum2_0)
			{
			case GEnum2.const_1:
				return -2;
			case GEnum2.AEBDAE01:
				return 0;
			case GEnum2.E0B2481F:
				return 2;
			case GEnum2.const_4:
				return 1;
			case GEnum2.A63A5505:
				return -3;
			case GEnum2.const_6:
				break;
			case GEnum2.F2005C17:
				return 3;
			}
		}
		catch
		{
		}
		return 0;
	}

	internal string method_126(string FD3B9E99)
	{
		string string_ = "[{\"name\":\"password\", \"value\":\"" + String_3 + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + FD3B9E99 + "\", \"type\":\"text\"}]";
		return EC39B39B("TurnOn2FA", string_);
	}

	internal string method_127(string string_16)
	{
		string string_17 = "[{\"name\":\"password\", \"value\":\"" + String_3 + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_16 + "\", \"type\":\"text\"}]";
		return EC39B39B("TurnOff2FA", string_17);
	}

	internal string method_128(string string_16, string BBBED897)
	{
		string string_17 = "[{\"name\":\"password\", \"value\":\"" + String_3 + "\", \"type\":\"text\"},{\"name\":\"newpassword\", \"value\":\"" + string_16 + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + BBBED897 + "\", \"type\":\"text\"}]";
		return EC39B39B("ChangePass", string_17);
	}

	internal string method_129(string AF8D173B)
	{
		string string_ = "[{\"name\":\"password\", \"value\":\"" + String_3 + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + AF8D173B + "\", \"type\":\"text\"}]";
		return EC39B39B("DeletePhone", string_);
	}

	internal string method_130(string string_16, string D111E4B2)
	{
		string string_17 = "[{\"name\":\"password\", \"value\":\"" + String_3 + "\", \"type\":\"text\"},{\"name\":\"email\", \"value\":\"" + string_16.ToLower() + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + D111E4B2 + "\", \"type\":\"text\"}]";
		return EC39B39B("DeleteOtherEmail", string_17);
	}

	internal string A7399C26(string B9A85DA8, string string_16)
	{
		string string_17 = "[{\"name\":\"password\", \"value\":\"" + String_3 + "\", \"type\":\"text\"},{\"name\":\"email\", \"value\":\"" + B9A85DA8.ToLower() + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_16 + "\", \"type\":\"text\"}]";
		return EC39B39B("AddMailAccountCenter", string_17);
	}

	internal string FC35740A(string EA9F138C, string string_16)
	{
		string string_17 = "[{\"name\":\"email\", \"value\":\"" + EA9F138C.ToLower() + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_16 + "\", \"type\":\"text\"}]";
		return EC39B39B("SubmitOtpAddMail", string_17);
	}

	internal bool method_131(string A92B680A)
	{
		method_14("https://mbasic.facebook.com/entercode.php?cp=" + A92B680A.B7ADB703() + "&source_verified=m_settings&redirect_to_unified_contact_setting_page");
		string text = "[href*=\"/entercode.php\"][href*=\"step=resend\"]";
		if (method_28(text, 30.0))
		{
			method_40(2.0);
			FB967934(text);
			return true;
		}
		return false;
	}

	public string method_132(string string_16, string string_17, string A1826534, string string_18, int int_8)
	{
		if (method_3())
		{
			return "";
		}
		return RunCodeChrome($"ResolveFunCaptcha('{string_16}', '{string_17}', '{A1826534}', '{string_18}', {int_8})");
	}

	public bool method_133(int int_8)
	{
		if (method_3())
		{
			return false;
		}
		string text = RunCodeChrome($"SwitchToFrame({int_8})");
		return text.ToLower() == "true";
	}

	public bool method_134()
	{
		if (method_3())
		{
			return false;
		}
		string text = RunCodeChrome("SwitchToParentFrame()");
		return text.ToLower() == "true";
	}

	internal void B4208418(string string_16, int C8893E34)
	{
		method_14("https://www.facebook.com/profile.php?sk=about_work_and_education&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		for (int num = 60; !method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000; method_40(2.0))
		{
			string text = D817272A(0.0, new List<string> { "//*[text()=\"Add a workplace\"]", "//*[@aria-label=\"Company\"]//input" });
			string text2 = text;
			string text3 = text2;
			if (!(text3 == "//*[text()=\"Add a workplace\"]"))
			{
				if (text3 == "//*[@aria-label=\"Company\"]//input")
				{
					if (method_28("[role=\"listbox\"]>li"))
					{
						F51C9FAA("[role=\"listbox\"]>li");
						method_40(2.0);
						method_19("[aria-label=\"Save\" i]");
						method_40(2.0);
						D38FD12D("//*[@aria-label=\"Company\"]//input", 60);
						break;
					}
					C68A3308(text);
					D4AB1315(text, string_16);
					method_40(2.0);
				}
				continue;
			}
			if (method_28("//*[starts-with(text(),\"Works at \")]"))
			{
				switch (C8893E34)
				{
				case 2:
					if (method_28("//*[@role=\"menuitem\"]//*[text()=\"Delete workplace\"]"))
					{
						F51C9FAA("//*[@role=\"menuitem\"]//*[text()=\"Delete workplace\"]");
					}
					else if (method_28("[role=\"dialog\"] [aria-label=\"Confirm\"]"))
					{
						F51C9FAA("[role=\"dialog\"] [aria-label=\"Confirm\"]");
					}
					else
					{
						F51C9FAA("//*[@aria-label=\"Options\"][./parent::*/parent::*//*[starts-with(text(),\"Works at \")]]");
					}
					continue;
				case 1:
					return;
				}
			}
			method_19(text);
		}
	}

	private void method_135()
	{
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = D817272A(0.0, new List<string> { "[href^=\"/profile/edit/exp/work/detail/\"]", "[href*=\"/editprofile/experience/delete/\"]" });
			if (!(text == ""))
			{
				F51C9FAA(text);
				method_40(1.0);
				continue;
			}
			break;
		}
	}

	internal void AF813608(string string_16, int int_8)
	{
		method_14("https://www.facebook.com/profile.php?sk=about_work_and_education&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		for (int num = 60; !method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000; method_40(2.0))
		{
			string text = D817272A(0.0, new List<string> { "//*[text()=\"Add high school\"]", "//*[@aria-label=\"School\"]//input" });
			string text2 = text;
			string text3 = text2;
			if (!(text3 == "//*[text()=\"Add high school\"]"))
			{
				if (text3 == "//*[@aria-label=\"School\"]//input")
				{
					if (method_28("[role=\"listbox\"]>li"))
					{
						F51C9FAA("[role=\"listbox\"]>li");
						method_40(2.0);
						method_19("[aria-label=\"Save\" i]");
						method_40(2.0);
						D38FD12D("//*[@aria-label=\"School\"]//input", 60);
						break;
					}
					C68A3308(text);
					D4AB1315(text, string_16);
					method_40(2.0);
				}
				continue;
			}
			if (method_28("//*[starts-with(text(),\"Went to \")]"))
			{
				switch (int_8)
				{
				case 2:
					if (method_28("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]"))
					{
						F51C9FAA("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]");
					}
					else if (method_28("[role=\"dialog\"] [aria-label=\"Confirm\"]"))
					{
						F51C9FAA("[role=\"dialog\"] [aria-label=\"Confirm\"]");
					}
					else
					{
						F51C9FAA("//*[@aria-label=\"Options\"][./parent::*/parent::*//*[starts-with(text(),\"Went to \")]]");
					}
					continue;
				case 1:
					return;
				}
			}
			method_19(text);
		}
	}

	private void E0875685()
	{
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = D817272A(0.0, new List<string> { "#education [href^=\"/profile/edit/exp/edu/detail/\"]", "[href*=\"/editprofile/experience/delete/\"]" });
			if (!(text == ""))
			{
				F51C9FAA(text);
				method_40(1.0);
				continue;
			}
			break;
		}
	}

	internal void CB0D9E33(string string_16, int F80BE023)
	{
		method_14("https://www.facebook.com/profile.php?sk=about_work_and_education&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		for (int num = 60; !method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000; method_40(2.0))
		{
			string text = D817272A(0.0, new List<string> { "//*[text()=\"Add college\"]", "//*[@aria-label=\"School\"]//input" });
			string text2 = text;
			string text3 = text2;
			if (!(text3 == "//*[text()=\"Add college\"]"))
			{
				if (text3 == "//*[@aria-label=\"School\"]//input")
				{
					if (method_28("[role=\"listbox\"]>li"))
					{
						F51C9FAA("[role=\"listbox\"]>li");
						method_40(2.0);
						method_19("[aria-label=\"Save\" i]");
						method_40(2.0);
						D38FD12D("//*[@aria-label=\"School\"]//input", 60);
						break;
					}
					C68A3308(text);
					D4AB1315(text, string_16);
					method_40(2.0);
				}
				continue;
			}
			if (method_28("//*[starts-with(text(),\"Studied at \")]"))
			{
				switch (F80BE023)
				{
				case 2:
					if (method_28("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]"))
					{
						F51C9FAA("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]");
					}
					else if (method_28("[role=\"dialog\"] [aria-label=\"Confirm\"]"))
					{
						F51C9FAA("[role=\"dialog\"] [aria-label=\"Confirm\"]");
					}
					else
					{
						F51C9FAA("//*[@aria-label=\"Options\"][./parent::*/parent::*//*[starts-with(text(),\"Studied at \")]]");
					}
					continue;
				case 1:
					return;
				}
			}
			method_19(text);
		}
	}

	internal void method_136(string string_16)
	{
		method_14("https://www.facebook.com/profile.php?sk=about_places&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = D817272A(0.0, new List<string> { "//*[text()=\"Add current city\"]", "//input[@aria-label=\"Current city\"]", "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Current city\"]]" });
			switch (text)
			{
			case "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Current city\"]]":
				if (method_28("//*[text()=\"Edit current city\"]"))
				{
					F51C9FAA("//*[text()=\"Edit current city\"]");
				}
				else
				{
					method_19(text);
				}
				break;
			case "//input[@aria-label=\"Current city\"]":
				if (!method_28("[role=\"listbox\"]>li"))
				{
					C68A3308(text);
					D4AB1315(text, string_16);
					method_40(2.0);
					break;
				}
				F51C9FAA("[role=\"listbox\"]>li");
				method_40(2.0);
				method_19("[aria-label=\"Save\" i]");
				method_40(2.0);
				D38FD12D(text, 60);
				return;
			case "//*[text()=\"Add current city\"]":
				method_19(text);
				break;
			}
			method_40(2.0);
		}
	}

	internal void method_137(string string_16)
	{
		method_14("https://www.facebook.com/profile.php?sk=about_places&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = D817272A(0.0, new List<string> { "//*[text()=\"Add hometown\"]", "//input[@aria-label=\"Hometown\"]", "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Hometown\"]]" });
			switch (text)
			{
			case "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Hometown\"]]":
				if (method_28("//*[text()=\"Edit hometown\"]"))
				{
					F51C9FAA("//*[text()=\"Edit hometown\"]");
				}
				else
				{
					method_19(text);
				}
				break;
			case "//input[@aria-label=\"Hometown\"]":
				if (!method_28("[role=\"listbox\"]>li"))
				{
					C68A3308(text);
					D4AB1315(text, string_16);
					method_40(2.0);
					break;
				}
				F51C9FAA("[role=\"listbox\"]>li");
				method_40(2.0);
				method_19("[aria-label=\"Save\" i]");
				method_40(2.0);
				D38FD12D(text, 60);
				return;
			case "//*[text()=\"Add hometown\"]":
				method_19(text);
				break;
			}
			method_40(2.0);
		}
	}

	internal bool A0A8C185(string DCBA219C)
	{
		if (method_28("[type=\"file\"]", 15.0))
		{
			method_40(1.0);
			DF8C060A("[type=\"file\"]", DCBA219C);
			method_40(1.0);
			D38FD12D(".html-div [role=\"button\"][aria-disabled=\"true\"]", 60);
			F51C9FAA(".html-div [role=\"button\"]:has(div>[role=\"none\"])");
			method_40(2.0);
			D38FD12D(".html-div [role=\"button\"][aria-disabled=\"true\"]", 60);
			return true;
		}
		return false;
	}

	public string method_138()
	{
		string text = "9e5f94bc-e8a4-4e73-b8be-63364c29d753";
		string string_ = "https://login.microsoftonline.com/common/oauth2/v2.0/authorize?client_id=" + text + "&response_type=code&redirect_uri=https%3A%2F%2Flocalhost%2F&response_mode=query&scope=offline_access https://outlook.office.com/IMAP.AccessAsUser.All https://outlook.office.com/POP.AccessAsUser.All https://outlook.office.com/EWS.AccessAsUser.All https://outlook.office.com/SMTP.Send&state=PvCYEqIiGX";
		method_14(string_);
		string text2 = "";
		for (int i = 0; i < 30; i++)
		{
			text2 = GClass6.A180121F(method_13(), "code=(.*?)&");
			if (text2 != "")
			{
				break;
			}
			string text3 = D817272A(0.0, new List<string> { "#idBtn_Accept", "#iLandingViewAction" });
			if (text3 != "")
			{
				E4A9D981(text3);
			}
			method_40(2.0);
		}
		if (text2 == "")
		{
			return "";
		}
		D182BC38 d182BC = new D182BC38();
		string_ = "https://login.microsoftonline.com/common/oauth2/v2.0/token";
		List<KeyValuePair<string, string>> list_ = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("client_id", text),
			new KeyValuePair<string, string>("code", text2),
			new KeyValuePair<string, string>("redirect_uri", "https://localhost/"),
			new KeyValuePair<string, string>("grant_type", "authorization_code")
		};
		string text4 = method_139(list_);
		string input = d182BC.method_0(string_, text4);
		string value = Regex.Match(input, "\"refresh_token\":\"(.*?)\"").Groups[1].Value;
		return value + "|" + text;
	}

	public string method_139(List<KeyValuePair<string, string>> list_0)
	{
		return string.Join("&", list_0.Select((KeyValuePair<string, string> A616AD85) => WebUtility.UrlEncode(A616AD85.Key) + "=" + WebUtility.UrlEncode(A616AD85.Value)));
	}

	internal void A8BCD80C(List<string> list_0)
	{
		string text = "[aria-label$=\" questions\"][role=\"dialog\"]";
		if (method_28(text + " input[type=\"radio\"]"))
		{
			int num = F9AC8B01(text + " input[type=\"radio\"]");
			for (int i = 0; i < num; i++)
			{
				method_19(text + " input[type=\"radio\"]|" + i);
			}
		}
		if (method_28(text + " textarea"))
		{
			int num2 = F9AC8B01(text + " textarea");
			for (int j = 0; j < num2; j++)
			{
				string f7BF148B = list_0[j % list_0.Count];
				method_20(text + " textarea|" + j);
				D4AB1315(text + " textarea|" + j, f7BF148B);
			}
		}
		if (method_28(text + " input[type=\"checkbox\"]"))
		{
			int num3 = F9AC8B01(text + " input[type=\"checkbox\"]");
			for (int k = 0; k < num3; k++)
			{
				method_19(text + " input[type=\"checkbox\"]|" + k);
			}
		}
		method_19("(//*[contains(@aria-label,\" questions\") and @role=\"dialog\"]//*[@aria-label=\"Submit\"])[last()]");
	}

	internal void C819502E(string string_16)
	{
		try
		{
			IWebElement toElement = method_18(string_16);
			Actions actions = new Actions(EC2DDB08);
			actions.MoveToElement(toElement).Perform();
		}
		catch (Exception)
		{
		}
	}

	internal void method_140(string string_16)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "1", "Single" },
			{ "2", "In a relationship" },
			{ "5", "Engaged" },
			{ "4", "Married" },
			{ "10", "In a civil union" },
			{ "11", "In a domestic partnership" },
			{ "3", "In an open relationship" },
			{ "6", "It's complicated" },
			{ "8", "Separated" },
			{ "9", "Divorced" },
			{ "7", "Widowed" }
		};
		string text = dictionary[string_16];
		method_14("https://www.facebook.com/profile.php?sk=about_family_and_relationships&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text2 = D817272A(0.0, new List<string> { "//*[text()=\"Add a relationship status\"]", "//*[text()=\"Relationship\"]/ancestor::*//*[@role=\"combobox\"]//span", "//*[@aria-label=\"Edit relationship\"]" });
			switch (text2)
			{
			case "//*[@aria-label=\"Edit relationship\"]":
				if (!method_28("//*[text()=\"" + text + "\"]"))
				{
					method_19(text2);
					break;
				}
				return;
			case "//*[text()=\"Relationship\"]/ancestor::*//*[@role=\"combobox\"]//span":
				if (!method_28("//*[@role=\"option\"]//*[text()=\"" + text + "\"]"))
				{
					F51C9FAA(text2);
					break;
				}
				F51C9FAA("//*[@role=\"option\"]//*[text()=\"" + text + "\"]");
				method_40(2.0);
				method_19("[aria-label=\"Save\" i]");
				method_40(2.0);
				D38FD12D(text2, 60);
				return;
			case "//*[text()=\"Add a relationship status\"]":
				method_19(text2);
				break;
			}
			method_40(2.0);
		}
	}

	internal void method_141(string string_16)
	{
		string text = "";
		string text2 = "";
		if (!(string_16 == "1"))
		{
			if (string_16 == "2")
			{
				text = "Male";
				text2 = "he/him";
			}
		}
		else
		{
			text = "Female";
			text2 = "she/her";
		}
		method_14("https://www.facebook.com/profile.php?sk=about_contact_and_basic_info&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!method_3() && !method_4() && Environment.TickCount - tickCount < num * 1000)
		{
			string text3 = D817272A(0.0, new List<string> { "[aria-label=\"Add your gender\"]", "[aria-haspopup=\"listbox\"][role=\"combobox\"]" });
			string text4 = text3;
			string text5 = text4;
			if (!(text5 == "[aria-label=\"Add your gender\"]"))
			{
				if (text5 == "[aria-haspopup=\"listbox\"][role=\"combobox\"]")
				{
					if (method_28("//*[@role=\"option\"]//*[text()=\"" + text + "\"]"))
					{
						F51C9FAA("//*[@role=\"option\"]//*[text()=\"" + text + "\"]");
						method_40(2.0);
						method_19("[aria-label=\"Save\" i]");
						method_40(2.0);
						D38FD12D("[aria-label=\"Save\" i]", 60);
					}
					else
					{
						F51C9FAA(text3);
					}
				}
			}
			else if (method_28("//*[@aria-label=\"Add your gender\"]/ancestor::*//*[text()=\"" + text + "\"]"))
			{
				if (method_28("//*[text()=\"" + text2 + "\"]"))
				{
					if (!method_28("//*[@role=\"option\"]//*[text()=\"" + text2 + "\"]"))
					{
						break;
					}
					F51C9FAA("//*[@role=\"option\"]//*[text()=\"" + text2 + "\"]");
					method_40(2.0);
					method_19("[aria-label=\"Save\" i]");
					method_40(2.0);
					D38FD12D("[aria-label=\"Save\" i]", 60);
				}
				else if (method_28("[aria-haspopup=\"listbox\"][role=\"combobox\"]"))
				{
					method_19("[aria-haspopup=\"listbox\"][role=\"combobox\"]");
				}
				else
				{
					F51C9FAA("[aria-label=\"Edit\"]");
				}
			}
			else
			{
				method_19(text3);
			}
			method_40(2.0);
		}
	}

	public void method_142(string E3B29C34, string string_16, int D427A6BE)
	{
		if (cd035E01_0 == null)
		{
			return;
		}
		D182BC38 d182BC = new D182BC38();
		string text = "{\r\n                \"profileId\": {profileId},\r\n                \"closeBrowser\": false,\r\n                \"parameters\": {input}\r\n            }";
		text = text.Replace("{profileId}", cd035E01_0.string_1);
		text = text.Replace("{input}", string_16);
		string json = d182BC.method_0("http://localhost:1010/api/scripts/execute/" + E3B29C34, text, "application/json");
		if (!Convert.ToBoolean(JObject.Parse(json)["success"]))
		{
			return;
		}
		method_40(3.0);
		text = "{\r\n                \"profileId\": {profileId}\r\n            }";
		text = text.Replace("{profileId}", cd035E01_0.string_1);
		int tickCount = Environment.TickCount;
		while (!method_3())
		{
			if (Environment.TickCount - tickCount < D427A6BE * 1000 && !method_4())
			{
				json = d182BC.method_0("http://localhost:1010/api/scripts/check-status/" + E3B29C34, text, "application/json");
				if (Convert.ToBoolean(JObject.Parse(json)["is_running"]))
				{
					method_40(3.0);
					continue;
				}
				break;
			}
			text = "{\r\n                        \"profileId\": {profileId},\r\n                        \"closeBrowser\": false,\r\n                    }";
			text = text.Replace("{profileId}", cd035E01_0.string_1);
			json = d182BC.method_0("http://localhost:1010/api/scripts/kill-excute/" + E3B29C34, text, "application/json");
			break;
		}
	}

	public string method_143()
	{
		string result = "";
		method_48();
		try
		{
			method_14("https://www.facebook.com/profile.php?locale=en_US");
			method_40(2.0);
			int tickCount = Environment.TickCount;
			int num = 60;
			while (!method_3() && !method_4() && Environment.TickCount - tickCount <= num * 1000)
			{
				string text = D817272A(0.0, new List<string> { "[aria-label=\"See options\" i]", "[role=\"listitem\"]" });
				string text2 = text;
				string text3 = text2;
				if (!(text3 == "[aria-label=\"See options\" i]"))
				{
					if (text3 == "[role=\"listitem\"]")
					{
						if (method_28("//*[contains(text(),' waitlist') or contains(text(),' waiting list')]"))
						{
							return "Waitlist";
						}
						return "Enable";
					}
					if (method_28("//*[text()=\"You're on the waitlist!\"]"))
					{
						return "Waitlist";
					}
				}
				else if (method_28("[role=\"menu\"] [role=\"menuitem\"]"))
				{
					if (!method_28("[role=\"menu\"] [role=\"menuitem\"][href*=\"meta_verified\"]"))
					{
						result = "No";
						break;
					}
					method_19("[role=\"menu\"] [role=\"menuitem\"][href*=\"meta_verified\"]");
				}
				else
				{
					method_19(text);
				}
				method_40(2.0);
			}
		}
		catch (Exception)
		{
		}
		method_49();
		return result;
	}

	internal string method_144(int int_8 = 0)
	{
		int num = 0;
		bool flag = false;
		try
		{
			string text = method_37();
			string text2 = "";
			string text3 = method_36();
			string bAAD = "https://www.facebook.com/api/graphql/";
			string aEBFB3A = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables={\"afterTime\":null,\"beforeTime\":null,\"count\":8,\"cursor\":null,\"gridMediaWidth\":230,\"omitPinnedPost\":true,\"postedBy\":null,\"privacy\":null,\"privacySelectorRenderLocation\":\"COMET_STREAM\",\"renderLocation\":\"timeline\",\"scale\":1,\"taggedInOnly\":null,\"id\":\"" + text3 + "\"}&doc_id=7860607297326640&locale=en_US";
			string text4 = E2081328(bAAD, aEBFB3A);
			num = text4.Split('\n').Length - 1;
			if (num == 1 && text4.Contains("timeline_grid_feed_units\":{\"edges\":[]}"))
			{
				return "0";
			}
			flag = text4.Split('\n').Last().Contains("\"has_next_page\":true");
			while (flag && int_8 > num && !method_4() && !method_3())
			{
				string text5 = JObject.Parse(text4.Split('\n').Last())["data"]!["page_info"]!["end_cursor"]!.ToString();
				aEBFB3A = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables={\"afterTime\":null,\"beforeTime\":null,\"count\":8,\"cursor\":\"" + text5 + "\",\"gridMediaWidth\":230,\"omitPinnedPost\":true,\"postedBy\":null,\"privacy\":null,\"privacySelectorRenderLocation\":\"COMET_STREAM\",\"renderLocation\":\"timeline\",\"scale\":1,\"taggedInOnly\":null,\"id\":\"" + text3 + "\"}&doc_id=7860607297326640&locale=en_US";
				text4 = E2081328(bAAD, aEBFB3A);
				num += text4.Split('\n').Length - 1;
				flag = text4.Split('\n').Last().Contains("\"has_next_page\":true");
			}
		}
		catch (Exception)
		{
		}
		return string.Format("{0}{1}", num, flag ? "+" : "");
	}

	public GClass8 method_145(string B5AAE517, string string_16, string string_17)
	{
		method_48();
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		bool flag = false;
		method_14("https://accountscenter.facebook.com/profiles/" + method_36() + "/name/?entrypoint=fb_account_center&locale=en_US");
		method_40(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (true)
		{
			if (!method_3() && !method_4())
			{
				if (Environment.TickCount - tickCount < num * 1000)
				{
					string text = D817272A(0.0, new List<string> { "[role=\"dialog\"] input[type=\"text\"][disabled]", "[role=\"dialog\"] input[type=\"text\"]", "[role=\"dialog\"] [role=\"list\"]>[role=\"listitem\"]" });
					switch (text)
					{
					case "[role=\"dialog\"] input[type=\"text\"]":
						if (E1A06100(text))
						{
							flag = true;
							int num2 = F9AC8B01(text);
							if (num2 == 3)
							{
								C68A3308("[role=\"dialog\"] [type=\"text\"]|0");
								D4AB1315("[role=\"dialog\"] [type=\"text\"]|0", string_17);
								method_40(1.0);
								C68A3308("[role=\"dialog\"] [type=\"text\"]|1");
								D4AB1315("[role=\"dialog\"] [type=\"text\"]|1", string_16);
							}
							else
							{
								C68A3308("[role=\"dialog\"] [type=\"text\"]|0");
								D4AB1315("[role=\"dialog\"] [type=\"text\"]|0", string_16 + " " + string_17);
							}
							method_40(1.0);
							C68A3308($"[role=\"dialog\"] [type=\"text\"]|{num2 - 1}");
							D4AB1315($"[role=\"dialog\"] [type=\"text\"]|{num2 - 1}", B5AAE517);
							method_40(1.0);
						}
						F51C9FAA("(//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[@role=\"none\"]//span])[last()]");
						goto IL_01e9;
					default:
						goto IL_01e9;
					case "[role=\"dialog\"] [role=\"list\"]>[role=\"listitem\"]":
						if (flag)
						{
							gClass.method_6("success", true);
						}
						else
						{
							gClass.method_6("error", "fail");
						}
						break;
					case "[role=\"dialog\"] input[type=\"text\"][disabled]":
						if (method_28("//*[text()=\"Leave page?\"]"))
						{
							gClass.method_6("success", true);
						}
						else
						{
							gClass.method_6("error", "fail");
						}
						break;
					}
				}
				else
				{
					gClass.method_6("error", "timeout");
				}
			}
			else
			{
				gClass.method_6("error", "chrome_closed");
			}
			break;
			IL_01e9:
			method_40(2.0);
			tickCount = Environment.TickCount;
		}
		method_49();
		return gClass;
	}

	[CompilerGenerated]
	private void BE17C8AA()
	{
		try
		{
			EC2DDB08.Quit();
		}
		catch (Exception)
		{
		}
	}

	[CompilerGenerated]
	private bool method_146()
	{
		return C497E611(0) || method_28("//*[text()=\"Leave page?\"]");
	}
}
