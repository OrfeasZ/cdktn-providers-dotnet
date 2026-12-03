using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HdinsightInteractiveQueryCluster
{
    [JsiiInterface(nativeType: typeof(IHdinsightInteractiveQueryClusterComponentVersion), fullyQualifiedName: "azurerm.hdinsightInteractiveQueryCluster.HdinsightInteractiveQueryClusterComponentVersion")]
    public interface IHdinsightInteractiveQueryClusterComponentVersion
    {
        /// <summary>The version of Interactive Query which should be used for this HDInsight Interactive Query Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_interactive_query_cluster#interactive_hive HdinsightInteractiveQueryCluster#interactive_hive}
        /// </remarks>
        [JsiiProperty(name: "interactiveHive", typeJson: "{\"primitive\":\"string\"}")]
        string InteractiveHive
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IHdinsightInteractiveQueryClusterComponentVersion), fullyQualifiedName: "azurerm.hdinsightInteractiveQueryCluster.HdinsightInteractiveQueryClusterComponentVersion")]
        internal sealed class _Proxy : DeputyBase, azurerm.HdinsightInteractiveQueryCluster.IHdinsightInteractiveQueryClusterComponentVersion
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The version of Interactive Query which should be used for this HDInsight Interactive Query Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_interactive_query_cluster#interactive_hive HdinsightInteractiveQueryCluster#interactive_hive}
            /// </remarks>
            [JsiiProperty(name: "interactiveHive", typeJson: "{\"primitive\":\"string\"}")]
            public string InteractiveHive
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
