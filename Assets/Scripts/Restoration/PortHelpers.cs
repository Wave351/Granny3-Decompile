// Helpers for conditions that also store a value; they always return true so the rest of the condition still runs.
public static class PortHelpers
{
	public static bool Seq<T>(T value)
	{
		return true;
	}

	public static bool Do(System.Action action)
	{
		action();
		return true;
	}
}
