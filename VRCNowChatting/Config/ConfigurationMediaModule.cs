namespace VRCNowChatting.Config;

public class ConfigurationMediaModule : ConfigurationModule
{
	public override bool Enabled { get; set; } = true;
	public override int UpdateRateMs { get; set; } = 1500;

	public string Format { get; set; } =
		"🎵 {{ artist }} - {{ title }} ({{ duration(position) }} / {{ duration(mpris:length) }})";

	public string PausedFormat { get; set; } = "⏸️ Paused";
}