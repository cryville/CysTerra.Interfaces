using Cryville.EEW.ComponentModel;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Cryville.EEW {
	/// <summary>
	/// Represents a worker that gets historical events from a source.
	/// </summary>
	/// <remarks>
	/// For now, types implementing this interface should also implement <see cref="ISourceWorker" />.
	/// </remarks>
	public interface IHistorySourceWorker : IDisposable, INamedComponent {
		/// <summary>
		/// Raised when historical events are received.
		/// </summary>
		/// <remarks>
		/// <para>The <see cref="IHistoricalEventHolder" /> instances should be valid until the task returned by the handler is completed.</para>
		/// <para>Should be raised only once per call to <see cref="RunAsync(CancellationToken)" />.</para>
		/// </remarks>
		event AsyncHandler<IEnumerable<IHistoricalEventHolder>>? HistoryReceived;

		/// <summary>
		/// Runs the worker.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The task.</returns>
		Task RunAsync(CancellationToken cancellationToken);
	}
}
