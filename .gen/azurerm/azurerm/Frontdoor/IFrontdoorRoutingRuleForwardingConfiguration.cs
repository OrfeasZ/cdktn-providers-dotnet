using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    [JsiiInterface(nativeType: typeof(IFrontdoorRoutingRuleForwardingConfiguration), fullyQualifiedName: "azurerm.frontdoor.FrontdoorRoutingRuleForwardingConfiguration")]
    public interface IFrontdoorRoutingRuleForwardingConfiguration
    {
        /// <summary>The name of the Backend Pool to forward the incoming traffic to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#backend_pool_name Frontdoor#backend_pool_name}
        /// </remarks>
        [JsiiProperty(name: "backendPoolName", typeJson: "{\"primitive\":\"string\"}")]
        string BackendPoolName
        {
            get;
        }

        /// <summary>The minimum caching duration (in ISO8601 notation e.g. `P1DT2H` for 1 day and 2 hours). Needs to be greater than 0 and smaller than 365 days. `cache_duration` works only in combination with `cache_enabled` set to `true`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_duration Frontdoor#cache_duration}
        /// </remarks>
        [JsiiProperty(name: "cacheDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CacheDuration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether to enable caching.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_enabled Frontdoor#cache_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "cacheEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? CacheEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of query parameters. Works only in combination with `cache_query_parameter_strip_directive` set to `StripAllExcept` or `StripOnly`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_query_parameters Frontdoor#cache_query_parameters}
        /// </remarks>
        [JsiiProperty(name: "cacheQueryParameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? CacheQueryParameters
        {
            get
            {
                return null;
            }
        }

        /// <summary>The cache behaviour in relation to query string parameters.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_query_parameter_strip_directive Frontdoor#cache_query_parameter_strip_directive}
        /// </remarks>
        [JsiiProperty(name: "cacheQueryParameterStripDirective", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CacheQueryParameterStripDirective
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether to use dynamic compression when caching.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_use_dynamic_compression Frontdoor#cache_use_dynamic_compression}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "cacheUseDynamicCompression", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? CacheUseDynamicCompression
        {
            get
            {
                return null;
            }
        }

        /// <summary>Path to use when constructing the request to forward to the backend. This functions as a URL Rewrite.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#custom_forwarding_path Frontdoor#custom_forwarding_path}
        /// </remarks>
        [JsiiProperty(name: "customForwardingPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CustomForwardingPath
        {
            get
            {
                return null;
            }
        }

        /// <summary>Protocol to use when redirecting.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#forwarding_protocol Frontdoor#forwarding_protocol}
        /// </remarks>
        [JsiiProperty(name: "forwardingProtocol", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ForwardingProtocol
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFrontdoorRoutingRuleForwardingConfiguration), fullyQualifiedName: "azurerm.frontdoor.FrontdoorRoutingRuleForwardingConfiguration")]
        internal sealed class _Proxy : DeputyBase, azurerm.Frontdoor.IFrontdoorRoutingRuleForwardingConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the Backend Pool to forward the incoming traffic to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#backend_pool_name Frontdoor#backend_pool_name}
            /// </remarks>
            [JsiiProperty(name: "backendPoolName", typeJson: "{\"primitive\":\"string\"}")]
            public string BackendPoolName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The minimum caching duration (in ISO8601 notation e.g. `P1DT2H` for 1 day and 2 hours). Needs to be greater than 0 and smaller than 365 days. `cache_duration` works only in combination with `cache_enabled` set to `true`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_duration Frontdoor#cache_duration}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CacheDuration
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether to enable caching.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_enabled Frontdoor#cache_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? CacheEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A list of query parameters. Works only in combination with `cache_query_parameter_strip_directive` set to `StripAllExcept` or `StripOnly`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_query_parameters Frontdoor#cache_query_parameters}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheQueryParameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? CacheQueryParameters
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The cache behaviour in relation to query string parameters.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_query_parameter_strip_directive Frontdoor#cache_query_parameter_strip_directive}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheQueryParameterStripDirective", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CacheQueryParameterStripDirective
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether to use dynamic compression when caching.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#cache_use_dynamic_compression Frontdoor#cache_use_dynamic_compression}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "cacheUseDynamicCompression", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? CacheUseDynamicCompression
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Path to use when constructing the request to forward to the backend. This functions as a URL Rewrite.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#custom_forwarding_path Frontdoor#custom_forwarding_path}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "customForwardingPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CustomForwardingPath
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Protocol to use when redirecting.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#forwarding_protocol Frontdoor#forwarding_protocol}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forwardingProtocol", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ForwardingProtocol
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
