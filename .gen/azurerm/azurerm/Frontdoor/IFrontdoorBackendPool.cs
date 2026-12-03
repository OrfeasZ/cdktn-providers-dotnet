using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Frontdoor
{
    [JsiiInterface(nativeType: typeof(IFrontdoorBackendPool), fullyQualifiedName: "azurerm.frontdoor.FrontdoorBackendPool")]
    public interface IFrontdoorBackendPool
    {
        /// <summary>backend block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#backend Frontdoor#backend}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.Frontdoor.IFrontdoorBackendPoolBackend" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "backend", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.frontdoor.FrontdoorBackendPoolBackend\"},\"kind\":\"array\"}}]}}")]
        object Backend
        {
            get;
        }

        /// <summary>The name of the `backend_pool_health_probe` block within this resource to use for this `Backend Pool`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#health_probe_name Frontdoor#health_probe_name}
        /// </remarks>
        [JsiiProperty(name: "healthProbeName", typeJson: "{\"primitive\":\"string\"}")]
        string HealthProbeName
        {
            get;
        }

        /// <summary>The name of the `backend_pool_load_balancing` block within this resource to use for this `Backend Pool`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#load_balancing_name Frontdoor#load_balancing_name}
        /// </remarks>
        [JsiiProperty(name: "loadBalancingName", typeJson: "{\"primitive\":\"string\"}")]
        string LoadBalancingName
        {
            get;
        }

        /// <summary>The name of the Backend Pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#name Frontdoor#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IFrontdoorBackendPool), fullyQualifiedName: "azurerm.frontdoor.FrontdoorBackendPool")]
        internal sealed class _Proxy : DeputyBase, azurerm.Frontdoor.IFrontdoorBackendPool
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>backend block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#backend Frontdoor#backend}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.Frontdoor.IFrontdoorBackendPoolBackend" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "backend", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.frontdoor.FrontdoorBackendPoolBackend\"},\"kind\":\"array\"}}]}}")]
            public object Backend
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The name of the `backend_pool_health_probe` block within this resource to use for this `Backend Pool`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#health_probe_name Frontdoor#health_probe_name}
            /// </remarks>
            [JsiiProperty(name: "healthProbeName", typeJson: "{\"primitive\":\"string\"}")]
            public string HealthProbeName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the `backend_pool_load_balancing` block within this resource to use for this `Backend Pool`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#load_balancing_name Frontdoor#load_balancing_name}
            /// </remarks>
            [JsiiProperty(name: "loadBalancingName", typeJson: "{\"primitive\":\"string\"}")]
            public string LoadBalancingName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the Backend Pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/frontdoor#name Frontdoor#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
