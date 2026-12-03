using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HorizondbCluster
{
    [JsiiInterface(nativeType: typeof(IHorizondbClusterReadWritePoolCompute), fullyQualifiedName: "azurerm.horizondbCluster.HorizondbClusterReadWritePoolCompute")]
    public interface IHorizondbClusterReadWritePoolCompute
    {
        /// <summary>The compute generation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#generation HorizondbCluster#generation}
        /// </remarks>
        [JsiiProperty(name: "generation", typeJson: "{\"primitive\":\"number\"}")]
        double Generation
        {
            get;
        }

        /// <summary>The processor type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#processor HorizondbCluster#processor}
        /// </remarks>
        [JsiiProperty(name: "processor", typeJson: "{\"primitive\":\"string\"}")]
        string Processor
        {
            get;
        }

        /// <summary>The provisioned compute capacity in vCores.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#vcores HorizondbCluster#vcores}
        /// </remarks>
        [JsiiProperty(name: "vcores", typeJson: "{\"primitive\":\"number\"}")]
        double Vcores
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IHorizondbClusterReadWritePoolCompute), fullyQualifiedName: "azurerm.horizondbCluster.HorizondbClusterReadWritePoolCompute")]
        internal sealed class _Proxy : DeputyBase, azurerm.HorizondbCluster.IHorizondbClusterReadWritePoolCompute
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The compute generation.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#generation HorizondbCluster#generation}
            /// </remarks>
            [JsiiProperty(name: "generation", typeJson: "{\"primitive\":\"number\"}")]
            public double Generation
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The processor type.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#processor HorizondbCluster#processor}
            /// </remarks>
            [JsiiProperty(name: "processor", typeJson: "{\"primitive\":\"string\"}")]
            public string Processor
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The provisioned compute capacity in vCores.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#vcores HorizondbCluster#vcores}
            /// </remarks>
            [JsiiProperty(name: "vcores", typeJson: "{\"primitive\":\"number\"}")]
            public double Vcores
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
