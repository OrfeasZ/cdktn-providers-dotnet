using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.HdinsightSparkCluster
{
    [JsiiInterface(nativeType: typeof(IHdinsightSparkClusterSecurityProfile), fullyQualifiedName: "azurerm.hdinsightSparkCluster.HdinsightSparkClusterSecurityProfile")]
    public interface IHdinsightSparkClusterSecurityProfile
    {
        /// <summary>The resource ID of the Azure Active Directory Domain Service.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#aadds_resource_id HdinsightSparkCluster#aadds_resource_id}
        /// </remarks>
        [JsiiProperty(name: "aaddsResourceId", typeJson: "{\"primitive\":\"string\"}")]
        string AaddsResourceId
        {
            get;
        }

        /// <summary>The name of the Azure Active Directory Domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#domain_name HdinsightSparkCluster#domain_name}
        /// </remarks>
        [JsiiProperty(name: "domainName", typeJson: "{\"primitive\":\"string\"}")]
        string DomainName
        {
            get;
        }

        /// <summary>The username of the Azure Active Directory Domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#domain_username HdinsightSparkCluster#domain_username}
        /// </remarks>
        [JsiiProperty(name: "domainUsername", typeJson: "{\"primitive\":\"string\"}")]
        string DomainUsername
        {
            get;
        }

        /// <summary>The user password of the Azure Active Directory Domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#domain_user_password HdinsightSparkCluster#domain_user_password}
        /// </remarks>
        [JsiiProperty(name: "domainUserPassword", typeJson: "{\"primitive\":\"string\"}")]
        string DomainUserPassword
        {
            get;
        }

        /// <summary>A list of the LDAPS URLs to communicate with the Azure Active Directory.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#ldaps_urls HdinsightSparkCluster#ldaps_urls}
        /// </remarks>
        [JsiiProperty(name: "ldapsUrls", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] LdapsUrls
        {
            get;
        }

        /// <summary>The User Assigned Identity for the HDInsight Cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#msi_resource_id HdinsightSparkCluster#msi_resource_id}
        /// </remarks>
        [JsiiProperty(name: "msiResourceId", typeJson: "{\"primitive\":\"string\"}")]
        string MsiResourceId
        {
            get;
        }

        /// <summary>A list of the distinguished names for the cluster user groups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#cluster_users_group_dns HdinsightSparkCluster#cluster_users_group_dns}
        /// </remarks>
        [JsiiProperty(name: "clusterUsersGroupDns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ClusterUsersGroupDns
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IHdinsightSparkClusterSecurityProfile), fullyQualifiedName: "azurerm.hdinsightSparkCluster.HdinsightSparkClusterSecurityProfile")]
        internal sealed class _Proxy : DeputyBase, azurerm.HdinsightSparkCluster.IHdinsightSparkClusterSecurityProfile
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The resource ID of the Azure Active Directory Domain Service.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#aadds_resource_id HdinsightSparkCluster#aadds_resource_id}
            /// </remarks>
            [JsiiProperty(name: "aaddsResourceId", typeJson: "{\"primitive\":\"string\"}")]
            public string AaddsResourceId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the Azure Active Directory Domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#domain_name HdinsightSparkCluster#domain_name}
            /// </remarks>
            [JsiiProperty(name: "domainName", typeJson: "{\"primitive\":\"string\"}")]
            public string DomainName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The username of the Azure Active Directory Domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#domain_username HdinsightSparkCluster#domain_username}
            /// </remarks>
            [JsiiProperty(name: "domainUsername", typeJson: "{\"primitive\":\"string\"}")]
            public string DomainUsername
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The user password of the Azure Active Directory Domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#domain_user_password HdinsightSparkCluster#domain_user_password}
            /// </remarks>
            [JsiiProperty(name: "domainUserPassword", typeJson: "{\"primitive\":\"string\"}")]
            public string DomainUserPassword
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of the LDAPS URLs to communicate with the Azure Active Directory.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#ldaps_urls HdinsightSparkCluster#ldaps_urls}
            /// </remarks>
            [JsiiProperty(name: "ldapsUrls", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] LdapsUrls
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The User Assigned Identity for the HDInsight Cluster.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#msi_resource_id HdinsightSparkCluster#msi_resource_id}
            /// </remarks>
            [JsiiProperty(name: "msiResourceId", typeJson: "{\"primitive\":\"string\"}")]
            public string MsiResourceId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of the distinguished names for the cluster user groups.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/hdinsight_spark_cluster#cluster_users_group_dns HdinsightSparkCluster#cluster_users_group_dns}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "clusterUsersGroupDns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ClusterUsersGroupDns
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
