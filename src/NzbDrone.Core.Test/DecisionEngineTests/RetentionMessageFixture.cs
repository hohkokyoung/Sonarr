using System;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.Configuration;
using NzbDrone.Core.DecisionEngine.Specifications;
using NzbDrone.Core.Indexers;
using NzbDrone.Core.Parser.Model;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.DecisionEngineTests
{
    // Phase 7 trial (e), Carol: pins the rejection message the UI shows.
    [TestFixture]
    public class RetentionMessageFixture : CoreTest<RetentionSpecification>
    {
        [Test]
        public void should_say_why_an_old_release_is_rejected()
        {
            Mocker.GetMock<IConfigService>().SetupGet(c => c.Retention).Returns(10);
            var remoteEpisode = new RemoteEpisode
            {
                Release = new ReleaseInfo { DownloadProtocol = DownloadProtocol.Usenet, PublishDate = DateTime.UtcNow.AddDays(-100) }
            };

            Subject.IsSatisfiedBy(remoteEpisode, new()).Message.Should().Be("Older than configured retention");
        }
    }
}
