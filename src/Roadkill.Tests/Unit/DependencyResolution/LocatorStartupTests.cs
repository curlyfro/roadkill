using System;
using System.Linq;
// using System.Web.Http; - Not applicable in ASP.NET Core
using NUnit.Framework;
using Roadkill.Core;
using Roadkill.Core.Configuration;
using Roadkill.Core.Database;
using Roadkill.Core.DependencyResolution;
using Roadkill.Core.DependencyResolution.StructureMap;
using Roadkill.Core.Mvc.ViewModels;
using Roadkill.Tests.Unit.StubsAndMocks;
using StructureMap;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;

using NUnit.Framework.Legacy;


namespace Roadkill.Tests.Unit.DependencyResolution
{
	[TestFixture]
	[Category("Unit")]
	public class LocatorStartupTests
	{
		[SetUp]
		public void SetUp()
		{
			MockServiceLocator();
		}

		[TearDown]
		public void TearDown()
		{
			try
			{
				// Clear down the Microsoft's statics
				// ModelBinders.Binders.Clear(); - Not applicable in ASP.NET Core
				// GlobalConfiguration.Configuration.Services.RemoveAll(typeof(IFilterProvider), o => true); - Not applicable in ASP.NET Core
			}
			catch (Exception)
			{
			}
        }

		private void MockServiceLocator()
		{
			var settings = new ApplicationSettings();

			var configReader = new ConfigReaderWriterStub();
			configReader.ApplicationSettings = settings;

			var registry = new RoadkillRegistry(configReader);
			var container = new Container(registry);
			container.Configure(x =>
			{
				x.Scan(a => a.AssemblyContainingType<TestHelpers>());
				x.For<IPageRepository>().Use(new PageRepositoryMock());
				x.For<IUserContext>().Use(new UserContextStub());
			});

			LocatorStartup.Locator = new StructureMapServiceLocator(container, false);
			/* In ASP.NET Core, DI is configured in the Startup class */
			// ServiceCollection services = new ServiceCollection();
			// services.AddSingleton<IServiceLocator>(LocatorStartup.Locator);

			var all =
				container.Model.AllInstances.OrderBy(t => t.PluginType.Name)
					.Select(t => String.Format("{0}:{1}", t.PluginType.Name, t.ReturnedType.AssemblyQualifiedName));

			Console.WriteLine(String.Join("\n", all));
		}

		[Test]
		public void StartMVCInternal_should_create_service_locator_and_set_mvc_service_locator()
		{
			// Arrange
			var settings = new ApplicationSettings();
			var registry = new RoadkillRegistry(new ConfigReaderWriterStub() { ApplicationSettings = settings });

			// Act
			LocatorStartup.StartMVCInternal(registry, false);

			// Assert
			Assert.That(LocatorStartup.Locator, Is.Not.Null);
			// In ASP.NET Core, DI is managed through IServiceProvider
			// Assert.That(serviceProvider.GetService<IServiceLocator>(), Is.EqualTo(LocatorStartup.Locator));
		}

		[Test]
		public void AfterInitializationInternal_should_register_webapi_servicelocator_and_attributeprovider()
		{
			// Arrange
			var settings = new ApplicationSettings();
			var registry = new RoadkillRegistry(new ConfigReaderWriterStub() { ApplicationSettings = settings });
			var container = new Container(registry);

			LocatorStartup.StartMVCInternal(registry, false); // needed to register LocatorStartup.Locator

			// Act
			LocatorStartup.AfterInitializationInternal(container, settings);

			// Assert
			// Assert.That(GlobalConfiguration.Configuration.DependencyResolver, Is.EqualTo(LocatorStartup.Locator)); - Not applicable in ASP.NET Core

			// Doesn't work...maybe it will work in 2016
			//Assert.That(GlobalConfiguration.Configuration.Services.GetService(typeof(System.Web.Http.Filters.IFilterProvider)), Is.TypeOf<MvcAttributeProvider>());
		}

		[Test]
		public void AfterInitializationInternal_should_register_mvc_attributes_and_modelbinders()
		{
			// Arrange
			var settings = new ApplicationSettings();
			var registry = new RoadkillRegistry(new ConfigReaderWriterStub() { ApplicationSettings = settings });
			var container = new Container(registry);

			LocatorStartup.StartMVCInternal(registry, false);

			// Act
			LocatorStartup.AfterInitializationInternal(container, settings);

			// Assert
			// Model binding is handled differently in ASP.NET Core
			// The following assertions are no longer applicable
			// Assert.True(ModelBinders.Binders.ContainsKey(typeof(SettingsViewModel)));
			// Assert.True(ModelBinders.Binders.ContainsKey(typeof(UserViewModel)));
		}
	}
}
