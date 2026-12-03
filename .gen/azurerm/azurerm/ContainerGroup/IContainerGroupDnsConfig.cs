using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerGroup
{
    [JsiiInterface(nativeType: typeof(IContainerGroupDnsConfig), fullyQualifiedName: "azurerm.containerGroup.ContainerGroupDnsConfig")]
    public interface IContainerGroupDnsConfig
    {
        /// <summary>A list of nameservers the containers will search out to resolve requests.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#nameservers ContainerGroup#nameservers}
        /// </remarks>
        [JsiiProperty(name: "nameservers", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Nameservers
        {
            get;
        }

        /// <summary>A list of [resolver configuration options](https://man7.org/linux/man-pages/man5/resolv.conf.5.html).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#options ContainerGroup#options}
        /// </remarks>
        [JsiiProperty(name: "options", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Options
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of search domains that DNS requests will search along.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#search_domains ContainerGroup#search_domains}
        /// </remarks>
        [JsiiProperty(name: "searchDomains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? SearchDomains
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerGroupDnsConfig), fullyQualifiedName: "azurerm.containerGroup.ContainerGroupDnsConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerGroup.IContainerGroupDnsConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of nameservers the containers will search out to resolve requests.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#nameservers ContainerGroup#nameservers}
            /// </remarks>
            [JsiiProperty(name: "nameservers", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Nameservers
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>A list of [resolver configuration options](https://man7.org/linux/man-pages/man5/resolv.conf.5.html).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#options ContainerGroup#options}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "options", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Options
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>A list of search domains that DNS requests will search along.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#search_domains ContainerGroup#search_domains}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "searchDomains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? SearchDomains
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
