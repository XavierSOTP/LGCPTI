using LGC.PTI.Common.Infrastructure.ExternalApi.Dtos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LGC.PTI.GraphQL.Transport.Tests
{
    [TestFixture]
    public class EmployeeSyncChangeDetectorTests
    {
        private static EmployeeOutDto Genetec() => new EmployeeOutDto
        {
            EmployeeNumber = "00410814", Pin = "00123",
            FirstName = "Xavier QSL", LastName = "Test",
            Department = "DEBARDEUR", Active = true
        };

        private static EmployeeInDto Pti() => new EmployeeInDto
        {
            EmployeeNumber = "00410814", Pin = "00123",
            FirstName = "Xavier QSL", LastName = "Test",
            Department = "DEBARDEUR", Active = true, Deleted = false
        };

        [Test]
        public void IdenticalData_IsMatchAndCanSkipUpdate()
        {
            Assert.True(EmployeeSyncChangeDetector.Matches(Genetec(), Pti()));
        }

        [Test]
        public void DifferentPinIncludingLeadingZeroes_RequiresUpdate()
        {
            var remote = Pti();
            remote.Pin = "123";
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), remote));
        }

        [Test]
        public void MissingRemotePin_CannotProveEquality()
        {
            var remote = Pti();
            remote.Pin = null;
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), remote));
        }

        [TestCase(true)]
        [TestCase(null)]
        public void DeletedOrUnknownRemoteState_CannotMatch(bool? deleted)
        {
            var remote = Pti();
            remote.Deleted = deleted;
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), remote));
        }

        [Test]
        public void DifferentFirstOrLastName_RequiresUpdate()
        {
            var first = Pti();
            first.FirstName = "Mario";
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), first));

            var last = Pti();
            last.LastName = "Other";
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), last));
        }

        [Test]
        public void DifferentDepartmentOrActiveState_RequiresUpdate()
        {
            var department = Pti();
            department.Department = "OTHER";
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), department));

            var active = Pti();
            active.Active = false;
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), active));
        }

        [Test]
        public void DifferentNumber_RequiresUpdate()
        {
            var remote = Pti();
            remote.EmployeeNumber = "00410815";
            Assert.False(EmployeeSyncChangeDetector.Matches(Genetec(), remote));
        }

        [Test]
        public void PinIsNotSerializedIntoLegacyJson()
        {
            var serialized = JObject.Parse(JsonConvert.SerializeObject(Pti()));
            Assert.IsNull(serialized["Pin"]);
            Assert.IsNull(serialized["pin"]);
        }
    }
}
