using System;
using System.Collections.Generic;

public class UnityMainThreadDispatcher : SingleBehaviour<UnityMainThreadDispatcher>
{
	private static readonly Queue<Action> executionQueue = new Queue<Action>();

	public void Enqueue (Action action)
	{
		lock (executionQueue) {
			executionQueue.Enqueue(action);
		}
	}

	private void Update ()
	{
		lock (executionQueue) {
			while (executionQueue.Count > 0) {
				executionQueue.Dequeue().Invoke();
			}
		}
	}
}
