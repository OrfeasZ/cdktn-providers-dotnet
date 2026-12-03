using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BotChannelFacebook
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.botChannelFacebook.BotChannelFacebookPage")]
    public class BotChannelFacebookPage : azurerm.BotChannelFacebook.IBotChannelFacebookPage
    {
        /// <summary>The Facebook Page Access Token for the Facebook Channel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/bot_channel_facebook#access_token BotChannelFacebook#access_token}
        /// </remarks>
        [JsiiProperty(name: "accessToken", typeJson: "{\"primitive\":\"string\"}")]
        public string AccessToken
        {
            get;
            set;
        }

        /// <summary>The Facebook Page ID for the Facebook Channel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/bot_channel_facebook#id BotChannelFacebook#id}
        ///
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public string Id
        {
            get;
            set;
        }
    }
}
