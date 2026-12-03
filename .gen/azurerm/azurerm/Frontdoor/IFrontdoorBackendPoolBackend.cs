using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    [JsiiInterface(nativeType: typeof(IFrontdoorBackendPoolBackend), fullyQualifiedName: "azurerm.frontdoor.FrontdoorBackendPoolBackend")]
    public interface IFrontdoorBackendPoolBackend
    {
        /// <summary>Location of the backend (IP address or FQDN).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#address Frontdoor#address}
        /// </remarks>
        [JsiiProperty(name: "address", typeJson: "{\"primitive\":\"string\"}")]
        string Address
        {
            get;
        }

        /// <summary>The value to use as the host header sent to the backend.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#host_header Frontdoor#host_header}
        /// </remarks>
        [JsiiProperty(name: "hostHeader", typeJson: "{\"primitive\":\"string\"}")]
        string HostHeader
        {
            get;
        }

        /// <summary>The HTTP TCP port number.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#http_port Frontdoor#http_port}
        /// </remarks>
        [JsiiProperty(name: "httpPort", typeJson: "{\"primitive\":\"number\"}")]
        double HttpPort
        {
            get;
        }

        /// <summary>The HTTPS TCP port number.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#https_port Frontdoor#https_port}
        /// </remarks>
        [JsiiProperty(name: "httpsPort", typeJson: "{\"primitive\":\"number\"}")]
        double HttpsPort
        {
            get;
        }

        /// <summary>Whether the backend is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#enabled Frontdoor#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Enabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Priority to use for load balancing.</summary>
        /// <remarks>
        /// Higher priorities will not be used for load balancing if any lower priority backend is healthy.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#priority Frontdoor#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Priority
        {
            get
            {
                return null;
            }
        }

        /// <summary>Weight of this endpoint for load balancing purposes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#weight Frontdoor#weight}
        /// </remarks>
        [JsiiProperty(name: "weight", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Weight
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IFrontdoorBackendPoolBackend), fullyQualifiedName: "azurerm.frontdoor.FrontdoorBackendPoolBackend")]
        internal sealed class _Proxy : DeputyBase, azurerm.Frontdoor.IFrontdoorBackendPoolBackend
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Location of the backend (IP address or FQDN).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#address Frontdoor#address}
            /// </remarks>
            [JsiiProperty(name: "address", typeJson: "{\"primitive\":\"string\"}")]
            public string Address
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The value to use as the host header sent to the backend.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#host_header Frontdoor#host_header}
            /// </remarks>
            [JsiiProperty(name: "hostHeader", typeJson: "{\"primitive\":\"string\"}")]
            public string HostHeader
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The HTTP TCP port number.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#http_port Frontdoor#http_port}
            /// </remarks>
            [JsiiProperty(name: "httpPort", typeJson: "{\"primitive\":\"number\"}")]
            public double HttpPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The HTTPS TCP port number.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#https_port Frontdoor#https_port}
            /// </remarks>
            [JsiiProperty(name: "httpsPort", typeJson: "{\"primitive\":\"number\"}")]
            public double HttpsPort
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>Whether the backend is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#enabled Frontdoor#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? Enabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Priority to use for load balancing.</summary>
            /// <remarks>
            /// Higher priorities will not be used for load balancing if any lower priority backend is healthy.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#priority Frontdoor#priority}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Priority
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Weight of this endpoint for load balancing purposes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#weight Frontdoor#weight}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "weight", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Weight
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
