using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.ZeroTrustAccessApplication
{
    [JsiiInterface(nativeType: typeof(IZeroTrustAccessApplicationDestinationsOverrides), fullyQualifiedName: "cloudflare.zeroTrustAccessApplication.ZeroTrustAccessApplicationDestinationsOverrides")]
    public interface IZeroTrustAccessApplicationDestinationsOverrides
    {
        /// <summary>The behavior to apply to matching requests. Available value: "public".</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_access_application#behavior ZeroTrustAccessApplication#behavior}
        /// </remarks>
        [JsiiProperty(name: "behavior", typeJson: "{\"primitive\":\"string\"}")]
        string Behavior
        {
            get;
        }

        /// <summary>The request path pattern to match.</summary>
        /// <remarks>
        /// Wildcards (<c>*</c>) are supported, but each path segment may have at most one wildcard. Unlike the <c>uri</c> in public destinations, override path patterns do not implicitly cover subpaths; to do that, use a wildcard.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_access_application#path_pattern ZeroTrustAccessApplication#path_pattern}
        /// </remarks>
        [JsiiProperty(name: "pathPattern", typeJson: "{\"primitive\":\"string\"}")]
        string PathPattern
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IZeroTrustAccessApplicationDestinationsOverrides), fullyQualifiedName: "cloudflare.zeroTrustAccessApplication.ZeroTrustAccessApplicationDestinationsOverrides")]
        internal sealed class _Proxy : DeputyBase, cloudflare.ZeroTrustAccessApplication.IZeroTrustAccessApplicationDestinationsOverrides
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The behavior to apply to matching requests. Available value: "public".</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_access_application#behavior ZeroTrustAccessApplication#behavior}
            /// </remarks>
            [JsiiProperty(name: "behavior", typeJson: "{\"primitive\":\"string\"}")]
            public string Behavior
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The request path pattern to match.</summary>
            /// <remarks>
            /// Wildcards (<c>*</c>) are supported, but each path segment may have at most one wildcard. Unlike the <c>uri</c> in public destinations, override path patterns do not implicitly cover subpaths; to do that, use a wildcard.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/zero_trust_access_application#path_pattern ZeroTrustAccessApplication#path_pattern}
            /// </remarks>
            [JsiiProperty(name: "pathPattern", typeJson: "{\"primitive\":\"string\"}")]
            public string PathPattern
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
