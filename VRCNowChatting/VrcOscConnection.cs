using System.Net;
using LucHeart.CoreOSC;

namespace VRCNowChatting;

public class VrcOscConnection : OscDuplex
{
	public VrcOscConnection(IPEndPoint listenerEndpoint, IPEndPoint remoteEndpoint)
		: base(listenerEndpoint, remoteEndpoint) { }

	/// <summary>
	/// You will be limited to 144 characters for chatbox text, and a maximum of 9 lines will be displayed, including new lines and word wrap.
	/// See <see href="https://docs.vrchat.com/docs/osc-as-input-controller#chatbox"/> for more information.
	/// </summary>
	public Task SendChatboxInputAsync(string message, bool immediate = true, bool soundEffect = true)
	{
		return SendAsync(new OscMessage("/chatbox/input", message, immediate, soundEffect));
	}

	public Task SendChatboxTypingAsync(bool state)
	{
		return SendAsync(new OscMessage("/chatbox/typing", state));
	}
}