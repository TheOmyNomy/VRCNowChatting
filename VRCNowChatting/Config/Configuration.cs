using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace VRCNowChatting.Config;

public class Configuration
{
	[JsonIgnore]
	private static readonly JsonSerializerSettings JsonSerializerSettings = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver(),
		Formatting = Formatting.Indented,
		NullValueHandling = NullValueHandling.Ignore
	};

	public string ListenerAddress { get; set; } = "127.0.0.1";
	public string ListenerPort { get; set; } = "9001";

	public string RemoteAddress { get; set; } = "127.0.0.1";
	public string RemotePort { get; set; } = "9000";

	public int MessageUpdateRateMs { get; set; } = 1500;
	public int UserMessageDisplayTimeMs { get; set; } = 15000;

	public bool TransparentBackground { get; set; } = false;

	public ConfigurationMediaModule MediaModule { get; set; } = new ConfigurationMediaModule();
	public ConfigurationStatusModule StatusModule { get; set; } = new ConfigurationStatusModule();

	public void Save(string path = "config.json")
	{
		string contents = JsonConvert.SerializeObject(this, Formatting.Indented, JsonSerializerSettings);
		File.WriteAllText(path, contents);
	}

	public static Configuration LoadOrDefault(string path = "config.json")
	{
		Configuration? result = null;

		if (File.Exists(path))
		{
			string contents = File.ReadAllText(path);
			result = JsonConvert.DeserializeObject<Configuration>(contents, JsonSerializerSettings);
		}

		if (result == null)
		{
			result = new Configuration();
			result.Save(path);
		}

		return result;
	}
}