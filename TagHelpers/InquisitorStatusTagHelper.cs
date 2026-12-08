using Microsoft.AspNetCore.Razor.TagHelpers;

namespace PROJEKATgAspDotNet.TagHelpers
{
    [HtmlTargetElement("inquisitor-status")]
    public class InquisitorStatusTagHelper : TagHelper
    {
        public string Label { get; set; } = "SYSTEM ONLINE";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.Attributes.SetAttribute("class", "status-pill glitch");
            output.Content.SetContent(Label.ToUpperInvariant());
        }
    }
}