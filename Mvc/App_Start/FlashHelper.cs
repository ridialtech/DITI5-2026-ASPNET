using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Mvc.App_Start
{
    public enum FlashLevel
    {
        Info = 1,
        Success = 2,
        Warning = 3,
        Danger = 4
    }

    public static class FlashHelper
    {
        public static void Flash(this Controller controller, string message, FlashLevel level)
        {
            string key = String.Format("flash-{0}", level.ToString().ToLower());

            IList<string> messages;
            if (controller.TempData.ContainsKey(key))
            {
                messages = controller.TempData[key] as IList<string>;
            }
            else
            {
                messages = new List<string>();
            }

            messages.Add(message);
            controller.TempData[key] = messages;
        }
    }
}
