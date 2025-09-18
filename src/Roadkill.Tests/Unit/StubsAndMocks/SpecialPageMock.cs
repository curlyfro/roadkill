using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Roadkill.Core.Mvc.Controllers;
using Roadkill.Core.Plugins;
using Microsoft.AspNetCore.Mvc;
using System.Web.Mvc;


namespace Roadkill.Tests.Unit.StubsAndMocks
{
	public class SpecialPageMock : SpecialPagePlugin
	{
		public override string Name
		{
			get { return "kay"; }
		}

		public override System.Web.Mvc.ActionResult GetResult(SpecialPagesController controller)
		{
			return new System.Web.Mvc.ContentResult() { Content = "Some content" };
		}
	}
}
