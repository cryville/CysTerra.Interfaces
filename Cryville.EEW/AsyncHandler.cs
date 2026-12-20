using Cryville.Common.Compat;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace Cryville.EEW {
	/// <summary>
	/// Represents the method that will handle an event asynchronously when the event provides data.
	/// </summary>
	/// <typeparam name="T">The type of the event data.</typeparam>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">The event data.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The task.</returns>
	/// <remarks>
	/// Should be invoked with one of the extension methods in <see cref="AsyncHandlerExtensions" />.
	/// </remarks>
	public delegate Task AsyncHandler<in T>(object sender, T e, CancellationToken cancellationToken);

	/// <summary>
	/// Provides a set of extension methods related to <see cref="AsyncHandler{T}" />.
	/// </summary>
	[SuppressMessage("Usage", "CRYVEEW1005", Justification = "Managed")]
	public static class AsyncHandlerExtensions {
		/// <summary>
		/// Invokes all the event subscribers and returns a task that waits for all of them to complete.
		/// </summary>
		/// <typeparam name="T">The type of the event data.</typeparam>
		/// <param name="handler">The handler.</param>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The event data.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The task that waits for all event subscribers to complete.</returns>
		public static Task InvokeAndWaitAllAsync<T>(this AsyncHandler<T> handler, object sender, T e, CancellationToken cancellationToken) {
			ThrowHelper.ThrowIfNull(handler);
#if NET9_0_OR_GREATER
			if (handler.HasSingleTarget)
				return handler.Invoke(sender, e, cancellationToken);
#endif
			var invocationList = handler.GetInvocationList();
			int taskCount = invocationList.Length;
#if !NET9_0_OR_GREATER
			if (taskCount == 1 && ReferenceEquals(invocationList[0], handler))
				return handler.Invoke(sender, e, cancellationToken);
#endif

			var tasks = new Task[taskCount];
			for (int i = 0; i < taskCount; i++) {
				tasks[i] = ((AsyncHandler<T>)invocationList[i]).InvokeAndWaitAllAsync(sender, e, cancellationToken);
			}
			return Task.WhenAll(tasks);
		}

		/// <summary>
		/// Invokes all the event subscribers and returns a task that waits for any of them to complete.
		/// </summary>
		/// <typeparam name="T">The type of the event data.</typeparam>
		/// <param name="handler">The handler.</param>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The event data.</param>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The task that waits for any event subscribers to complete.</returns>
		public static Task InvokeAndWaitAnyAsync<T>(this AsyncHandler<T> handler, object sender, T e, CancellationToken cancellationToken) {
			ThrowHelper.ThrowIfNull(handler);
#if NET9_0_OR_GREATER
			if (handler.HasSingleTarget)
				return handler.Invoke(sender, e, cancellationToken);
#endif
			var invocationList = handler.GetInvocationList();
			int taskCount = invocationList.Length;
#if !NET9_0_OR_GREATER
			if (taskCount == 1 && ReferenceEquals(invocationList[0], handler))
				return handler.Invoke(sender, e, cancellationToken);
#endif

			var tasks = new Task[taskCount];
			for (int i = 0; i < taskCount; i++) {
				tasks[i] = ((AsyncHandler<T>)invocationList[i]).InvokeAndWaitAnyAsync(sender, e, cancellationToken);
			}
			return Task.WhenAny(tasks);
		}
	}
}
