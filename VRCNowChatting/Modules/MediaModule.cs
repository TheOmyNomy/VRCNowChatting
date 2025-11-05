using VRCNowChatting.Config;

namespace VRCNowChatting.Modules;

public class MediaModule : ModuleBase<ConfigurationMediaModule>
{
	public MediaModule(ConfigurationMediaModule configuration) : base(configuration) { }

	public override string Execute()
	{
		if (!ShouldExecute)
			return LastText;

		string text = MediaHelper.GetCurrentPlayingSong(Configuration.Format, Configuration.PausedFormat);

		LastText = text;
		LastRunTime = DateTime.UtcNow;

		return text;
	}
}