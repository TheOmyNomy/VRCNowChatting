namespace VRCNowChatting.Config;

public abstract class ConfigurationModule
{
	public virtual bool Enabled { get; set; } = false;
	public abstract int UpdateRateMs { get; set; }
}