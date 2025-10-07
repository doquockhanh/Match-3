using System.Collections;
using System.Threading.Tasks;

namespace Match3
{
	public static class CoroutineExtensions
	{
		public static IEnumerator AsIEnumerator(this Task task)
		{
			while (!task.IsCompleted)
				yield return null;
		}
	}
}


