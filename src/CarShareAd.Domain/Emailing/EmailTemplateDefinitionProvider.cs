using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.TextTemplating;

namespace CarShareAd.Emailing
{
    public class EmailTemplateDefinitionProvider : TemplateDefinitionProvider
    {
        public override void Define(ITemplateDefinitionContext context)
        {
            context.Add(
                new TemplateDefinition(
                    EmailTemplates.Layout,
                    isLayout: true
                ).WithVirtualFilePath(
                    "/Emailing/Templates/Layout.tpl",
                    isInlineLocalized: true
                )
            );

            context.Add(
                new TemplateDefinition(
                    EmailTemplates.NewAdvertiser,
                    layout: EmailTemplates.Layout
                ).WithVirtualFilePath(
                    "/Emailing/Templates/NewAdvertiser.tpl",
                    isInlineLocalized: true
                )
            );

            context.Add(
               new TemplateDefinition(
                   EmailTemplates.NewLead,
                   layout: EmailTemplates.Layout
               ).WithVirtualFilePath(
                   "/Emailing/Templates/NewLead.tpl",
                   isInlineLocalized: true
               )
           );

            context.Add(
              new TemplateDefinition(
                  EmailTemplates.TabletHealthIssue,
                  layout: EmailTemplates.Layout
              ).WithVirtualFilePath(
                  "/Emailing/Templates/TabletHealthIssue.tpl",
                  isInlineLocalized: true
              )
          );

            context.Add(
             new TemplateDefinition(
                 EmailTemplates.NotifySuccessUnlockTablet,
                 layout: EmailTemplates.Layout
             ).WithVirtualFilePath(
                 "/Emailing/Templates/NotifySuccessUnlockTablet.tpl",
                 isInlineLocalized: true
             )
         );

            context.Add(
            new TemplateDefinition(
                EmailTemplates.NotifyFailedUnlockTablet,
                layout: EmailTemplates.Layout
            ).WithVirtualFilePath(
                "/Emailing/Templates/NotifyFailedUnlockTablet.tpl",
                isInlineLocalized: true
            )
        );

            context.Add(
           new TemplateDefinition(
               EmailTemplates.NotifyUnlockTabletModeBlock,
               layout: EmailTemplates.Layout
           ).WithVirtualFilePath(
               "/Emailing/Templates/NotifyUnlockTabletModeBlock.tpl",
               isInlineLocalized: true
           )
       );

            context.Add(
          new TemplateDefinition(
              EmailTemplates.SubscriptionStart,
              layout: EmailTemplates.Layout
          ).WithVirtualFilePath(
              "/Emailing/Templates/SubscriptionStart.tpl",
              isInlineLocalized: true
          )
      );

            context.Add(
       new TemplateDefinition(
           EmailTemplates.SubscriptionExpired,
           layout: EmailTemplates.Layout
       ).WithVirtualFilePath(
           "/Emailing/Templates/SubscriptionExpired.tpl",
           isInlineLocalized: true
       )
   );
        }
    }
}
