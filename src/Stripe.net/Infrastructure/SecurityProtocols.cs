namespace Stripe.Infrastructure
{
    using System.Net;

    /// <summary>
    /// <see cref="SecurityProtocolType"/> values that aren't defined in every target framework's
    /// reference assemblies.
    /// </summary>
    /// <remarks>
    /// The <c>ServicePointManager</c> code that uses these only runs on .NET Framework (the
    /// <c>net462</c> and <c>netstandard2.0</c> targets), and neither of those defines these
    /// members. The values are fixed by the platform, so we spell them out here instead of using
    /// the enum members directly.
    /// </remarks>
    internal static class SecurityProtocols
    {
        /// <summary>
        /// Lets the OS choose the protocol version. Added in .NET Framework 4.7, and the default
        /// for apps that target it or later.
        /// </summary>
        internal const SecurityProtocolType SystemDefault = (SecurityProtocolType)0;

        /// <summary>TLS 1.3. Added in .NET Framework 4.8.</summary>
        internal const SecurityProtocolType Tls13 = (SecurityProtocolType)12288;
    }
}
