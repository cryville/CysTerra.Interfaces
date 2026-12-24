using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Cryville.EEW {
	/// <summary>
	/// Represents a set of historical events to be fetched.
	/// </summary>
	public interface IHistoricalEventSetHolder : IHistoricalEventHolder {
		async Task<object?> IHistoricalEventHolder.GetEventAsync(CancellationToken cancellationToken) {
			await foreach (var e in GetEventsAsync(cancellationToken).ConfigureAwait(true)) {
				return e;
			}
			return null;
		}
		/// <summary>
		/// Gets the events.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The task.</returns>
		/// <remarks>
		/// It is recommended to order the events by time (earlier events first).
		/// </remarks>
		IAsyncEnumerable<object?> GetEventsAsync(CancellationToken cancellationToken);
	}
}
