using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

public class EvdevManager : IDisposable
{
	private const short POLLIN = 0x001;
	private const int O_RDONLY = 0;

	private Thread thread;
	private bool running;

	private List<int> fds = new();
	private List<string> paths = new();

	public event Action<int, string, input_event> OnEvent;

	public void Start (List<string> devicePaths)
	{
		if (running) {
			throw new Exception("Already running");
		}

		fds.Clear();
		paths.Clear();

		foreach (var path in devicePaths) {
			const int O_NONBLOCK = 0x800;
			int fd = open(path, O_RDONLY | O_NONBLOCK);
			if (fd >= 0) {
				fds.Add(fd);
				paths.Add(path);
			}
		}

		running = true;
		thread = new Thread(Run);
		thread.IsBackground = true;
		thread.Start();
	}

	public void Stop ()
	{
		running = false;

		foreach (var fd in fds) {
			close(fd);
		}

		fds.Clear();
		paths.Clear();

		if (thread != null && thread.IsAlive) {
			thread.Join();
		}
	}

	public void Restart (List<string> devicePaths)
	{
		Stop();
		Start(devicePaths);
	}

	public void Dispose ()
	{
		Stop();
	}

	private void Run ()
	{
		while (running && fds.Count > 0) {
			pollfd[] p = new pollfd[fds.Count];

			for (int i = 0; i < fds.Count; i++) {
				p[i].fd = fds[i];
				p[i].events = POLLIN;
			}

			int ret = poll(p, (uint)p.Length, 100);

			if (ret > 0) {
				for (int i = 0; i < p.Length; i++) {
					if ((p[i].revents & POLLIN) != 0) {
						input_event ev = new input_event();
						while (read(p[i].fd, ref ev, Marshal.SizeOf<input_event>()) > 0) {
							OnEvent?.Invoke(p[i].fd, paths[i], ev);
						}
					}
				}
			}
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	struct pollfd
	{
		public int fd;
		public short events;
		public short revents;
	}

	[StructLayout(LayoutKind.Sequential)]
	public struct input_event
	{
		public long tv_sec;
		public long tv_usec;
		public ushort type;
		public ushort code;
		public int value;
	}

	[DllImport("libc")]
	static extern int poll(pollfd[] fds, uint nfds, int timeout);

	[DllImport("libc", SetLastError = true)]
	static extern int open(string path, int flags);

	[DllImport("libc")]
	static extern int read(int fd, ref input_event ev, int size);

	[DllImport("libc")]
	static extern int close(int fd);
}
