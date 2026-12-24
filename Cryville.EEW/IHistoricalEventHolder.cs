using System;
using System.Threading;
using System.Threading.Tasks;

namespace Cryville.EEW {
	/// <summary>
	/// Represents a historical event to be fetched.
	/// </summary>
	/// <remarks>
	/// If an event holder can hold multiple events, implement the <see cref="IHistoricalEventSetHolder" /> interface instead.
	/// </remarks>
	public interface IHistoricalEventHolder {
		/// <summary>
		/// The time when the event occurs or is updated. May be <see langword="null" /> if the time is unknown or insignificant.
		/// </summary>
		DateTimeOffset? Time { get; }

		/// <summary>
		/// Gets the event.
		/// </summary>
		/// <param name="cancellationToken">A cancellation token.</param>
		/// <returns>The task.</returns>
		Task<object?> GetEventAsync(CancellationToken cancellationToken);
	}
}
