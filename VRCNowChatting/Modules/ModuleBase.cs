using VRCNowChatting.Config;

namespace VRCNowChatting.Modules;

public abstract class ModuleBase<T> where T : ConfigurationModule
{
	protected string LastText { get; set; } = string.Empty;
	protected DateTime LastRunTime { get; set; } = DateTime.MinValue;

	protected bool ShouldExecute =>
		DateTime.UtcNow - LastRunTime > TimeSpan.FromMilliseconds(Configuration.UpdateRateMs);

	protected readonly T Configuration;

	public ModuleBase(T configuration)
	{
		Configuration = configuration;
	}

	public abstract string Execute();
}