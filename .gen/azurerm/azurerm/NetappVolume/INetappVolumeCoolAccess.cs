using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NetappVolume
{
    [JsiiInterface(nativeType: typeof(INetappVolumeCoolAccess), fullyQualifiedName: "azurerm.netappVolume.NetappVolumeCoolAccess")]
    public interface INetappVolumeCoolAccess
    {
        /// <summary>The coolness period in days for the volume. Possible vales are between `2` and `183`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#coolness_period_in_days NetappVolume#coolness_period_in_days}
        /// </remarks>
        [JsiiProperty(name: "coolnessPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
        double CoolnessPeriodInDays
        {
            get;
        }

        /// <summary>The cool access retrieval policy for the volume.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#retrieval_policy NetappVolume#retrieval_policy}
        /// </remarks>
        [JsiiProperty(name: "retrievalPolicy", typeJson: "{\"primitive\":\"string\"}")]
        string RetrievalPolicy
        {
            get;
        }

        /// <summary>The cool access tiering policy for the volume.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#tiering_policy NetappVolume#tiering_policy}
        /// </remarks>
        [JsiiProperty(name: "tieringPolicy", typeJson: "{\"primitive\":\"string\"}")]
        string TieringPolicy
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INetappVolumeCoolAccess), fullyQualifiedName: "azurerm.netappVolume.NetappVolumeCoolAccess")]
        internal sealed class _Proxy : DeputyBase, azurerm.NetappVolume.INetappVolumeCoolAccess
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The coolness period in days for the volume. Possible vales are between `2` and `183`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#coolness_period_in_days NetappVolume#coolness_period_in_days}
            /// </remarks>
            [JsiiProperty(name: "coolnessPeriodInDays", typeJson: "{\"primitive\":\"number\"}")]
            public double CoolnessPeriodInDays
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The cool access retrieval policy for the volume.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#retrieval_policy NetappVolume#retrieval_policy}
            /// </remarks>
            [JsiiProperty(name: "retrievalPolicy", typeJson: "{\"primitive\":\"string\"}")]
            public string RetrievalPolicy
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The cool access tiering policy for the volume.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/netapp_volume#tiering_policy NetappVolume#tiering_policy}
            /// </remarks>
            [JsiiProperty(name: "tieringPolicy", typeJson: "{\"primitive\":\"string\"}")]
            public string TieringPolicy
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
