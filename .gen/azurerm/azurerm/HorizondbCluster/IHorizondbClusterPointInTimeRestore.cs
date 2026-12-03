using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HorizondbCluster
{
    [JsiiInterface(nativeType: typeof(IHorizondbClusterPointInTimeRestore), fullyQualifiedName: "azurerm.horizondbCluster.HorizondbClusterPointInTimeRestore")]
    public interface IHorizondbClusterPointInTimeRestore
    {
        /// <summary>The restore timestamp in RFC3339 format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#point_in_time_utc HorizondbCluster#point_in_time_utc}
        /// </remarks>
        [JsiiProperty(name: "pointInTimeUtc", typeJson: "{\"primitive\":\"string\"}")]
        string PointInTimeUtc
        {
            get;
        }

        /// <summary>The ID of the source HorizonDB Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#source_horizondb_cluster_id HorizondbCluster#source_horizondb_cluster_id}
        /// </remarks>
        [JsiiProperty(name: "sourceHorizondbClusterId", typeJson: "{\"primitive\":\"string\"}")]
        string SourceHorizondbClusterId
        {
            get;
        }

        /// <summary>The Azure Region of the source HorizonDB Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#source_location HorizondbCluster#source_location}
        /// </remarks>
        [JsiiProperty(name: "sourceLocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SourceLocation
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IHorizondbClusterPointInTimeRestore), fullyQualifiedName: "azurerm.horizondbCluster.HorizondbClusterPointInTimeRestore")]
        internal sealed class _Proxy : DeputyBase, azurerm.HorizondbCluster.IHorizondbClusterPointInTimeRestore
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The restore timestamp in RFC3339 format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#point_in_time_utc HorizondbCluster#point_in_time_utc}
            /// </remarks>
            [JsiiProperty(name: "pointInTimeUtc", typeJson: "{\"primitive\":\"string\"}")]
            public string PointInTimeUtc
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The ID of the source HorizonDB Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#source_horizondb_cluster_id HorizondbCluster#source_horizondb_cluster_id}
            /// </remarks>
            [JsiiProperty(name: "sourceHorizondbClusterId", typeJson: "{\"primitive\":\"string\"}")]
            public string SourceHorizondbClusterId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Azure Region of the source HorizonDB Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/horizondb_cluster#source_location HorizondbCluster#source_location}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sourceLocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SourceLocation
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
