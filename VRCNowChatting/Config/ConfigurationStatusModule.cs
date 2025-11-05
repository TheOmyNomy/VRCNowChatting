namespace VRCNowChatting.Config;

public class ConfigurationStatusModule : ConfigurationModule
{
	public override int UpdateRateMs { get; set; } = 6000;

	public string[] Messages { get; set; } = new string[]
	{
		"Hey! This is a test status message!",
		"And here's another one :)"
	};
}