using HD.Station.Contents.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Kendo.Mvc.UI;
using Kendo.Mvc;
using HD.Station.Kendo.Queryable.Extensions;
using FluentAssertions;
using HD.Station.MediaAssets;
using Xunit.Abstractions;
using Newtonsoft.Json;
using Kendo.Mvc.Extensions;
using HD.Station.Contents.Features.MAM.Contents.Models;

namespace HD.Station.Contents.Test
{
    public class KendoQueryExtensionsShould
    {
        private ITestOutputHelper _output;

        public KendoQueryExtensionsShould(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void SelectField_should()
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddLogging();
            serviceCollection.Configure<StoreOptions>(options => { });
            serviceCollection.AddDbContext<ContentsDbContext>(options => options.UseSqlServer("Data Source=172.16.201.214,1433;Initial Catalog=HDStationVNEWS;Persist Security Info=True;User ID=dev;Password=$upp0rt@HD;MultipleActiveResultSets=true;Encrypt=False"));

            var serviceProvider = serviceCollection.BuildServiceProvider();
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ContentsDbContext>();
                var contents = dbContext.Contents;

                var query = from c in contents
                                //join ce in episodes on c.Id equals ce.Id into temp
                                //from e in temp.DefaultIfEmpty()
                            join cp in dbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                            from p in cpjoin.DefaultIfEmpty()
                            select new ContentVM
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Code = c.Code,
                                Description = c.Description,
                                ContentTypeId = c.ContentTypeId,
                                ContentTypeName = c.ContentType.Name ?? "",
                                ProgrammeName = p.Name ?? "",
                                ProgrammeId = c.ProgrammeId,
                                Archived = c.Archived,
                                Duration = c.Duration,
                                Status = c.Status,
                                Revision = c.Revision,
                                CreatedUser = c.CreatedUser,
                                ModifiedUser = c.ModifiedUser,
                                CreatedDate = c.CreatedDate,
                                BroadcastDate = c.BroadcastDate,
                                OUId = c.OUId,
                                Group = c.Group,
                                RemovedUser = c.RemovedUser,
                                RemovedDate = c.RemovedDate,
                                ContentEpisode = c.Episode,
                                OTT = c.OTT,
                                SerializedProperties = c.SerializedProperties
                            };

                IQueryable query2 = query
                    .Where(c => EF.Functions.Like(c.Name, "%Test%"))
                    .OrderBy(c => c.CreatedDate)
                    ;
                var total = query2.SelectField<Guid>("Id").Count();
                _output.WriteLine($"Total: {total}");
                var take = Math.Min(10, total);
                query2 = query2
                    .Skip(0)
                    .Take(take);

                var result = query2.SelectField<Guid>("Id").ToList();
                result.Should().NotBeNull();
                result.Should().NotBeEmpty();
                result.Should().HaveCount(take);
                _output.WriteLine($"Ids: {JsonConvert.SerializeObject(result)}");

                var query3 = query
                    .Where(c => query2.SelectField<Guid>("Id").Contains(EF.Property<Guid>(c, "Id")));

                query3.Count().Should().Be(take);

                var result3 = query3.ToList();
                result3.Should().NotBeNull();
                result3.Should().NotBeEmpty();
                result3.Should().HaveCount(take);
                result3.Should().AllSatisfy(c =>
                {
                    c.Should().NotBeNull();
                    c.Id.Should().NotBeEmpty();
                    result.Should().Contain(c.Id);
                });

                Task t = Task.Run(() =>
                {
                    IQueryable query4 = query
                        .Where(c => query2.SelectField<Guid>("Id").Contains(c.Id));
                    var result4 = query3.Execute<ContentVM, ContentVM>(null);
                    result4.Should().NotBeNull();
                    foreach (var item in result4)
                    {
                        item.Should().NotBeNull();
                        (item is ContentVM _).Should().BeTrue();
                        if (item is ContentVM content)
                        {
                            content.Id.Should().NotBeEmpty();
                            result.Should().Contain(content.Id);
                            _output.WriteLine($"Id: {content.Id}");
                        }
                    }
                });
                Task.WaitAny(t, Task.Delay(1000));
            }
        }


        [Fact]
        public void CreateIdQuery_should()
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddLogging();
            serviceCollection.Configure<StoreOptions>(options => { });
            serviceCollection.AddDbContext<ContentsDbContext>(options => options.UseSqlServer("Data Source=172.16.201.214,1433;Initial Catalog=HDStationVNEWS;Persist Security Info=True;User ID=dev;Password=$upp0rt@HD;MultipleActiveResultSets=true;Encrypt=False"));

            var serviceProvider = serviceCollection.BuildServiceProvider();
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ContentsDbContext>();
                var contents = dbContext.Contents;

                var query = from c in contents
                                //join ce in episodes on c.Id equals ce.Id into temp
                                //from e in temp.DefaultIfEmpty()
                            join cp in dbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                            from p in cpjoin.DefaultIfEmpty()
                            select new ContentVM
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Code = c.Code,
                                Description = c.Description,
                                ContentTypeId = c.ContentTypeId,
                                ContentTypeName = c.ContentType.Name ?? "",
                                ProgrammeName = p.Name ?? "",
                                ProgrammeId = c.ProgrammeId,
                                Archived = c.Archived,
                                Duration = c.Duration,
                                Status = c.Status,
                                Revision = c.Revision,
                                CreatedUser = c.CreatedUser,
                                ModifiedUser = c.ModifiedUser,
                                CreatedDate = c.CreatedDate,
                                BroadcastDate = c.BroadcastDate,
                                OUId = c.OUId,
                                Group = c.Group,
                                RemovedUser = c.RemovedUser,
                                RemovedDate = c.RemovedDate,
                                ContentEpisode = c.Episode,
                                OTT = c.OTT,
                                SerializedProperties = c.SerializedProperties
                            };

                var request = new DataSourceRequest
                {
                    Page = 1,
                    PageSize = 10,
                    Sorts = new List<SortDescriptor>
                    {
                        new SortDescriptor("CreatedDate", ListSortDirection.Ascending)
                    },
                    Filters = new List<IFilterDescriptor>
                    {
                        new FilterDescriptor("Name", FilterOperator.Contains, "Test")
                    }
                };

                var idQuery = query.CreateIdQuery(request);
                _output.WriteLine($"IdQuery: {idQuery.ToQueryString()}");
                var total = idQuery.Count();
                _output.WriteLine($"Total: {total}");

                var resultQuery = query
                    .Where(c => idQuery.Contains(EF.Property<Guid>(c, "Id")));

                _output.WriteLine($"ResultQuery: {resultQuery.ToQueryString()}");

                var result = resultQuery.Execute<ContentVM, object>(c => new
                {
                    c.Id,
                    c.Code,
                    c.Status
                });

                foreach (var item in result)
                {
                    item.Should().NotBeNull();
                    if (item is ContentVM content)
                    {
                        content.Id.Should().NotBeEmpty();
                        _output.WriteLine($"Id: {content.Id}");
                    }
                    else
                    {
                        _output.WriteLine($"Item: {JsonConvert.SerializeObject(item)}");
                    }
                }
            }
        }

        [Fact]
        public void CreateDataSourceResult_should()
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddLogging();
            serviceCollection.Configure<StoreOptions>(options => { });
            serviceCollection.AddDbContext<ContentsDbContext>(options => options.UseSqlServer("Data Source=172.16.201.214,1433;Initial Catalog=HDStationVNEWS;Persist Security Info=True;User ID=dev;Password=$upp0rt@HD;MultipleActiveResultSets=true;Encrypt=False"));

            var serviceProvider = serviceCollection.BuildServiceProvider();
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ContentsDbContext>();
                var contents = dbContext.Contents;

                var query = from c in contents
                                //join ce in episodes on c.Id equals ce.Id into temp
                                //from e in temp.DefaultIfEmpty()
                            join cp in dbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                            from p in cpjoin.DefaultIfEmpty()
                            select new ContentVM
                            {
                                Id = c.Id,
                                Name = c.Name,
                                Code = c.Code,
                                Description = c.Description,
                                ContentTypeId = c.ContentTypeId,
                                ContentTypeName = c.ContentType.Name ?? "",
                                ProgrammeName = p.Name ?? "",
                                ProgrammeId = c.ProgrammeId,
                                Archived = c.Archived,
                                Duration = c.Duration,
                                Status = c.Status,
                                Revision = c.Revision,
                                CreatedUser = c.CreatedUser,
                                ModifiedUser = c.ModifiedUser,
                                CreatedDate = c.CreatedDate,
                                BroadcastDate = c.BroadcastDate,
                                OUId = c.OUId,
                                Group = c.Group,
                                RemovedUser = c.RemovedUser,
                                RemovedDate = c.RemovedDate,
                                ContentEpisode = c.Episode,
                                OTT = c.OTT,
                                SerializedProperties = c.SerializedProperties
                            };

                var request = new DataSourceRequest
                {
                    Page = 1,
                    PageSize = 10,
                    Sorts = new List<SortDescriptor>
                    {
                        new SortDescriptor("CreatedDate", ListSortDirection.Ascending)
                    },
                    Filters = new List<IFilterDescriptor>
                    {
                        new FilterDescriptor("Name", FilterOperator.Contains, "Test")
                    }
                };

                var result = query.CreateDataSourceResult(request, null, c => new ContentVM1
                {
                    Id = c.Id,
                    Code = c.Code
                });

                foreach (var item in result.Data)
                {
                    item.Should().NotBeNull();
                    (item is ContentVM1 _).Should().BeTrue();
                    if (item is ContentVM1 content)
                    {
                        content.Id.Should().NotBeEmpty();
                        _output.WriteLine($"Id: {content.Id}");
                    }
                }
            }
        }

    }
    internal class ContentVM1
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
    }
}
