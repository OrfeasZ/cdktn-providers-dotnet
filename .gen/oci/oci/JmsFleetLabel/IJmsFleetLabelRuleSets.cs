using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.JmsFleetLabel
{
    [JsiiInterface(nativeType: typeof(IJmsFleetLabelRuleSets), fullyQualifiedName: "oci.jmsFleetLabel.JmsFleetLabelRuleSets")]
    public interface IJmsFleetLabelRuleSets
    {
        /// <summary>rules block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_fleet_label#rules JmsFleetLabel#rules}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.JmsFleetLabel.IJmsFleetLabelRuleSetsRules" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "rules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.jmsFleetLabel.JmsFleetLabelRuleSetsRules\"},\"kind\":\"array\"}}]}}")]
        object Rules
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IJmsFleetLabelRuleSets), fullyQualifiedName: "oci.jmsFleetLabel.JmsFleetLabelRuleSets")]
        internal sealed class _Proxy : DeputyBase, oci.JmsFleetLabel.IJmsFleetLabelRuleSets
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>rules block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_fleet_label#rules JmsFleetLabel#rules}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="oci.JmsFleetLabel.IJmsFleetLabelRuleSetsRules" />)[]</para>
            /// </remarks>
            [JsiiProperty(name: "rules", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"oci.jmsFleetLabel.JmsFleetLabelRuleSetsRules\"},\"kind\":\"array\"}}]}}")]
            public object Rules
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
