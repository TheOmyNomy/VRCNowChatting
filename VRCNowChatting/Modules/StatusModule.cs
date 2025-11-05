using VRCNowChatting.Config;

namespace VRCNowChatting.Modules;

public class StatusModule : ModuleBase<ConfigurationStatusModule>
{
	private int _currentIndex = 0;

	public StatusModule(ConfigurationStatusModule configuration) : base(configuration) { }

	public override string Execute()
	{
		if (!ShouldExecute)
			return LastText;

		string text = Configuration.Messages[_currentIndex];
		_currentIndex = (_currentIndex + 1) % Configuration.Messages.Length;

		LastText = text;
		LastRunTime = DateTime.UtcNow;

		return text;
	}
}