using System.Net;
using System.Text;
using VRCNowChatting.Config;
using VRCNowChatting.Modules;

namespace VRCNowChatting;

public static class Program
{
	private static Configuration _configuration = null!;
	private static CancellationTokenSource _cancellationTokenSource = null!;

	private static VrcOscConnection _connection = null!;

	private static string _message = string.Empty;
	private static DateTime _lastUserMessageTime = DateTime.MinValue;

	private static void Main()
	{
		_configuration = Configuration.LoadOrDefault();
		_cancellationTokenSource = new CancellationTokenSource();

		IPEndPoint listenerEndPoint =
			IPEndPoint.Parse($"{_configuration.ListenerAddress}:{_configuration.ListenerPort}");
		IPEndPoint remoteEndPoint =
			IPEndPoint.Parse($"{_configuration.RemoteAddress}:{_configuration.RemotePort}");

		_connection = new VrcOscConnection(listenerEndPoint, remoteEndPoint);

		Task messageManagerTask = Task.Factory.StartNew(MessageManagerAsync, TaskCreationOptions.LongRunning);
		Task moduleManagerTask = Task.Factory.StartNew(ModuleManagerAsync, TaskCreationOptions.LongRunning);

		ProcessUserInput();

		_cancellationTokenSource.Cancel();
		Task.WaitAll(messageManagerTask, moduleManagerTask);

		_connection.Dispose();
	}

	private static void ProcessUserInput()
	{
		StringBuilder messageBuilder = new StringBuilder();

		while (true)
		{
			Console.Clear();
			Console.Write("Message: " + messageBuilder);

			ConsoleKeyInfo keyInfo = Console.ReadKey();

			if (keyInfo.Key == ConsoleKey.Escape)
				break;

			if (keyInfo.Key == ConsoleKey.Enter)
			{
				_message = messageBuilder.ToString();
				_lastUserMessageTime = DateTime.UtcNow;

				messageBuilder.Clear();
				continue;
			}

			if (keyInfo.Key == ConsoleKey.Backspace)
			{
				if (messageBuilder.Length > 0)
					messageBuilder.Remove(messageBuilder.Length - 1, 1);
			}
			else
				messageBuilder.Append(keyInfo.KeyChar);

			_connection.SendChatboxTypingAsync(messageBuilder.Length > 0);
		}
	}

	private static async Task MessageManagerAsync()
	{
		const string transparentBackgroundStr = "\u0003\u001f";

		while (!_cancellationTokenSource.Token.IsCancellationRequested)
		{
			string message = _message;

			if (_configuration.TransparentBackground && message.Length < 143)
				message += transparentBackgroundStr;

			await _connection.SendChatboxInputAsync(message);
			await Task.Delay(_configuration.MessageUpdateRateMs, _cancellationTokenSource.Token);
		}
	}

	private static async Task ModuleManagerAsync()
	{
		StatusModule statusModule = new StatusModule(_configuration.StatusModule);
		MediaModule mediaModule = new MediaModule(_configuration.MediaModule);

		StringBuilder textBuilder = new StringBuilder();

		while (!_cancellationTokenSource.Token.IsCancellationRequested)
		{
			await Task.Delay(250, _cancellationTokenSource.Token);

			if (DateTime.UtcNow - _lastUserMessageTime <
			    TimeSpan.FromMilliseconds(_configuration.UserMessageDisplayTimeMs))
				continue;

			textBuilder.Clear();

			if (_configuration.StatusModule.Enabled)
				textBuilder.AppendLine(statusModule.Execute());

			if (_configuration.MediaModule.Enabled)
				textBuilder.AppendLine(mediaModule.Execute());

			_message = textBuilder.ToString().Trim();
		}
	}
}