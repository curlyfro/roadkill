using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Http;
using Microsoft.AspNetCore.Http;
using Moq;
using NUnit.Framework;
using Roadkill.Core;
using Roadkill.Core.Configuration;
using Roadkill.Core.Database;
using Roadkill.Core.DependencyResolution;
using Roadkill.Core.Extensions;
using Roadkill.Core.Mvc.Controllers;
using Roadkill.Core.Mvc.ViewModels;
using Roadkill.Core.Services;
using Roadkill.Tests.Unit.StubsAndMocks;
using Roadkill.Tests.Unit.StubsAndMocks.Mvc;
using Microsoft.AspNetCore.Mvc;

using NUnit.Framework.Legacy;

using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.AspNetCore.Mvc.ViewEngines;


namespace Roadkill.Tests.Unit.Extensions
{
	[TestFixture]
	[Category("Unit")]
	public class HtmlHelperLinkExtensionsTests
	{
		// Objects for the HtmlHelper
		private MocksAndStubsContainer _container;
		private ApplicationSettings _applicationSettings;
		private IUserContext _context;
		private UserServiceMock _userService;
		private PageService _pageService;
		private SettingsService _settingsService;
		private WikiController _wikiController;
		private IHtmlHelper _htmlHelper;
		private ViewContext _viewContext;

		[SetUp]
		public void Setup()
		{
			// WikiController setup (use WikiController as it's the one typically used by views)
			_container = new MocksAndStubsContainer();

			_applicationSettings = _container.ApplicationSettings;
			_context = _container.UserContext;
			_settingsService = _container.SettingsService;
			_userService = _container.UserService;
			_pageService = _container.PageService;

			_wikiController = new WikiController(_applicationSettings, _userService, _pageService, _context, _settingsService);
			_wikiController.SetFakeControllerContext("~/wiki/index/1");

			// HtmlHelper setup
			var modelMetadataProvider = new EmptyModelMetadataProvider();
			var viewDataDictionary = new ViewDataDictionary(modelMetadataProvider, new ModelStateDictionary());
			var mockHttpContext = new Mock<HttpContext>();
			var mockTempDataProvider = new Mock<ITempDataProvider>();
			var tempDataDictionary = new TempDataDictionary(mockHttpContext.Object, mockTempDataProvider.Object);
			_viewContext = new ViewContext(_wikiController.ControllerContext, new Mock<IView>().Object, viewDataDictionary, tempDataDictionary, new StringWriter());

// Create a mock for IHtmlHelper instead of using the old HtmlHelper constructor
			var mockHtmlHelper = new Mock<IHtmlHelper>();
			_htmlHelper = mockHtmlHelper.Object;
		}

		[Test]
		public void loginstatus_should_contain_link_and_username_in_text_when_user_is_loggedin()
		{
			// Arrange
			_context.CurrentUser = "editor";
			string expectedHtml = "<a href=\"/user/profile\">Logged in as editor</a>";

			// Act
			string actualHtml = _htmlHelper.LoginStatus().ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void loginstatus_should_contain_login_link_and_guest_in_text_when_user_is_anonymous()
		{
			// Arrange
			_context.CurrentUser = "";
			string expectedHtml = "Not logged in";

			// Act
			string actualHtml = _htmlHelper.LoginStatus().ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void settingslink_should_render_link_html_when_logged_in_as_admin()
		{
			// Arrange
			_userService.AddUser("admin@localhost", "admin", "password", true, true);
			Guid userId = _userService.ListAdmins().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "@<a href=\"/settings\">Site settings</a>~";

			// Act
			string actualHtml = _htmlHelper.SettingsLink("@","~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void settingslink_should_not_render_html_when_logged_in_as_editor()
		{
			// Arrange
			_userService.AddUser("editor@localhost", "admin", "password", false, true);
			Guid userId = _userService.ListEditors().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "";

			// Act
			string actualHtml = _htmlHelper.SettingsLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void settingslink_should_not_render_html_when_anonymous_user()
		{
			// Arrange
			_context.CurrentUser = "";
			string expectedHtml = "";

			// Act
			string actualHtml = _htmlHelper.SettingsLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void filemanagerlink_should_render_link_html_when_logged_in_as_admin()
		{
			// Arrange
			_userService.AddUser("admin@localhost", "admin", "password", true, true);
			Guid userId = _userService.ListAdmins().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "@<a href=\"/filemanager\">Manage files</a>~";

			// Act
			string actualHtml = _htmlHelper.FileManagerLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void filemanagerlink_should_render_link_html_when_logged_in_as_editor()
		{
			// Arrange
			_userService.AddUser("editor@localhost", "editor", "password", false, true);
			Guid userId = _userService.ListEditors().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "@<a href=\"/filemanager\">Manage files</a>~";

			// Act
			string actualHtml = _htmlHelper.FileManagerLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void filemanagerlink_should_not_render_html_when_anonymous_user()
		{
			// Arrange
			_context.CurrentUser = "";
			string expectedHtml = "";

			// Act
			string actualHtml = _htmlHelper.FileManagerLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void loginlink_should_render_login_html_when_anonymous_user()
		{
			// Arrange
			_context.CurrentUser = "";
			string expectedHtml = "@<a href=\"/user/login?returnurl=~%2fwiki%2findex%2f1\">Login</a>~";

			// Act
			string actualHtml = _htmlHelper.LoginLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void loginlink_should_render_logout_html_when_logged_in_as_editor()
		{
			// Arrange
			_userService.AddUser("editor@localhost", "editor", "password", false, true);
			Guid userId = _userService.ListEditors().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "@<a href=\"/user/logout\">Logout</a>~";

			// Act
			string actualHtml = _htmlHelper.LoginLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void loginlink_should_return_empty_string_when_windows_auth_is_enabled()
		{
			// Arrange
			_applicationSettings.UseWindowsAuthentication = true;
			string expectedHtml = "";

			// Act
			string actualHtml = _htmlHelper.LoginLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void newpagelink_should_render_link_html_when_logged_in_as_admin()
		{
			// Arrange
			_userService.AddUser("admin@localhost", "admin", "password", true, true);
			Guid userId = _userService.ListAdmins().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "@<a href=\"/pages/new\">New page</a>~";

			// Act
			string actualHtml = _htmlHelper.NewPageLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void newpagelink_should_render_link_html_when_logged_in_as_editor()
		{
			// Arrange
			_userService.AddUser("editor@localhost", "editor", "password", false, true);
			Guid userId = _userService.ListEditors().First().Id.Value;
			_context.CurrentUser = userId.ToString();

			string expectedHtml = "@<a href=\"/pages/new\">New page</a>~";

			// Act
			string actualHtml = _htmlHelper.NewPageLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void newpagelink_should_not_render_html_when_anonymous_user()
		{
			// Arrange
			_context.CurrentUser = "";
			string expectedHtml = "";

			// Act
			string actualHtml = _htmlHelper.NewPageLink("@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void mainpagelink_should_render_html_with_home_link()
		{
			// Arrange
			string expectedHtml = "@<a href=\"/\">the fun starts here</a>~";

			// Act
			string actualHtml = _htmlHelper.MainPageLink("the fun starts here", "@", "~").ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}


		[Test]
		public void pagelink_should_render_html_link_with_page_title_and_html_attributes()
		{
			// Arrange
			_pageService.AddPage(new PageViewModel() { Id = 7, Title = "Crispy Pancake Recipe" });
			string expectedHtml = "@<a data-merry=\"xmas\" href=\"/wiki/1/crispy%20pancake%20recipe\">captains log</a>~"; // the url will always be /wiki/1 because of the mock url setup

			// Act
			string actualHtml = _htmlHelper.PageLink("captains log", "Crispy Pancake Recipe", new { data_merry = "xmas" }, "@", "~", _pageService).ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}

		[Test]
		public void pagelink_should_render_html_with_no_link_when_page_does_not_exist()
		{
			// Arrange
			string expectedHtml = "captains log"; // the url will always be /wiki/1 because of the mock url setup

			// Act
			string actualHtml = _htmlHelper.PageLink("captains log", "Random page that doesnt exist", new { data_merry = "xmas" }, "@", "~", _pageService).ToString();

			// Assert
			Assert.That(actualHtml, Is.EqualTo(expectedHtml));
		}
	}
}
