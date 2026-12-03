# Applied filters in server table requests

1. Completed — Validate the existing consumer and inspect the provisioning pilot.
2. Completed — Add the optional typed source and test paging, request replacement and compatibility.
3. Completed — Migrate the provisioning request table and verify the consumer suite.
4. In progress — Record evidence and deliver the library and pilot to their main branches.

The regression starts on page three with an outstanding request, applies
Delivered=true and checks one page-zero request and one bound index reset.
The next page keeps the filter. A late response from the canceled request
cannot replace the new results. All 1,521 library tests passed. The consumer
suite passed before and after migration (2,760 passed and 23 skipped).

The validated provisioning pilot is local commit 6bb3b6b6 in sufficit-blazor.
Its main push triggers both package publication and the server deployment.
A test pack required SUI >= 2.26.1203.229; the latest listed stable on the
feed was 2.26.1202.1812. The sibling build assigns the SUI dependency a
fresh timestamp at pack time. Publish a stable SUI containing the new API
and make the pilot's Packing configuration resolve that listed version
before pushing the consumer. Check its generated nuspec before delivery.
