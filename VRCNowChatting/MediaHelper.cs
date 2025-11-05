using System.Diagnostics;

namespace VRCNowChatting;

public static class MediaHelper
{
	private static string GetCommandOutput(string value)
	{
		Process process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = "/bin/bash",
				Arguments = $"-c \"{value}\"",
				UseShellExecute = false,
				RedirectStandardOutput = true,
				CreateNoWindow = true
			}
		};

		process.Start();
		return process.StandardOutput.ReadToEnd().Trim();
	}

	private static string GetAvailablePlayers()
	{
		return GetCommandOutput("playerctl --list-all");
	}

	private static string? GetCurrentPlayer()
	{
		string availablePlayers = GetAvailablePlayers();

		if (availablePlayers == "No players found")
			return null;

		string[] players = availablePlayers.Split('\n');

		foreach (string player in players)
		{
			string status = GetCommandOutput($"playerctl --player={player} status");

			if (status == "Playing")
				return player;
		}

		return null;
	}

	public static string GetCurrentPlayingSong(string format, string pausedFormat)
	{
		string? currentPlayer = GetCurrentPlayer();

		if (currentPlayer == null)
			return pausedFormat;

		return GetCommandOutput($"playerctl metadata --player={currentPlayer} --format '{format}'");
	}
}