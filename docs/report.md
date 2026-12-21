---
title: "*Bison* Project Report"
subtitle: |
  ITU BDSA 2026 Group 13\
  [github.com/ITU-BDSA2026-GROUP13/Bison](https://github.com/ITU-BDSA2026-GROUP13/Bison)
author:
  - "Jacob Bjerre Cordtz · jcor@itu.dk · github: Lolmate2k"
  - "Mikkel Sylvest Jensen · msyj@itu.dk · github: ZwagPoop21"
  - "Anders Jackson Pedersen · ajpe@itu.dk · github: Andersjape"
  - "Frederik Malling Thorsen · frmt@itu.dk · github: frmt-itu"
  - "Lasse Vinding · lasvi@itu.dk · github: LasseSPFS"
date: \today
toc: true
toc-depth: 2
geometry: margin=2.5cm
fontsize: 12pt
colorlinks: true
header-includes:
  - \let\oldtoc\tableofcontents
  - \renewcommand{\tableofcontents}{\oldtoc\clearpage}
  - \usepackage{float}
  - \floatplacement{figure}{H}
  - \usepackage{caption}
  - \captionsetup[figure]{labelformat=empty}
---

<style>
  .markdown-body {
    font-family: "Times New Roman", Times, serif;
  }
</style>


<!-- 
    The figures description might not show up in a preview of this report.
    This is because the formatting is made compatible with pandoc, which usually renders pdf in a different way than how hackmd, visual studios or some other .md editor renders markdown files.
    They can still fully be read in the source version of this file, since they are in the square brackets of the image-links.
-->

# *Bison* Project Report

**ITU BDSA 2026 Group 13**

Jacob Bjerre Cordtz · jcor@itu.dk · github: [Lolmate2k](https://github.com/Lolmate2k)
<br/>Mikkel Sylvest Jensen · msyj@itu.dk · github: [ZwagPoop21](https://github.com/ZwagPoop21)
<br/>Anders Jackson Pedersen · ajpe@itu.dk · github: [Andersjape](https://github.com/Andersjape)
<br/>Frederik Malling Thorsen · frmt@itu.dk · github: [frmt-itu](https://github.com/frmt-itu)
<br/>Lasse Vinding · lasvi@itu.dk · github: [LasseSPFS](https://github.com/LasseSPFS)

<div style="page-break-after: always; break-after: page;"></div>


[TOC]

<div style="page-break-after: always; break-after: page;"></div>


---

## 1 Design and Architecture of *Bison* 

### 1.1 Domain model

Bison is a web app where users can post observations of birds, write comments and make proposals for these observations. [Figure 1.1.1](#1.1.1) shows the full domain model for Bison.

![Figure 1.1.1: Domain model of Bison](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/domain-model-diagram.png){#1.1.1 width=100%}


An `Author` is a registered user, which inherits from `IdentityUser` in ASP\.NET, that provides the username, email and login data.

Authors write posts. `Post` is abstract, since each post is always an `Observation`, a `Comment` or a `Proposal`. An observation records a sighting of one `Taxon`. Other users can comment on it or propose a different taxon.

Taxa form a hierarchy in which each taxon has at most one parent. This allows observations to be filtered by a taxon, including all of its subtaxa. 
Each taxon also has a method `isSubTaxon(ancestor` that returns true if this taxon is `ancesto` itself or lies anywhere below it in the taxonomy. 

Users who delete their account can either delete their posts or anonymize them. A post can therefore exist without an author, and comments and proposals can exist without an observation if that observation is deleted. For this reason, these relationships are modeled as associations rather than compositions.


### 1.2 Architecture — In the small<span id="section-1.2"></span>

![Figure 1.2.1: Package diagram depicting how our web app fits into the Onion Architecture](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/Package-Onion-Diagram.png){#1.2.1 width=100%}

Each package lists the classes it contains. Dependency arrows between packages from different projects are generally are not drawn and  are instead implied by the project to project arrows. The exception are the subpackages of the `Bison.Tests` project, as arrows from each individual test package better show what that package tests.

#### The Domain Model ring
This layer consists of the following package, within the *Bison.Core* project directory:
* Bison.Core.Entities

The domain ring is the innermost ring of the onion and should contain no IO operations. In Bison this is shown as the orange circle in diagram (see [Figure 1.2.1](#1.2.1))).. 
The domain model is part of the Core project but distinguishes itself by not being dependent on any packages in the project, however some packages are dependent on it. 
It must be noted that it's dependent on the IdentityUser class from the ASP.NET Core Identity framework for user identification.
The domain model contains the classes that model the real-world concepts that Bison abstracts: users(`Author`), taxonomy(`Taxon`) and posts(observations, comments and proposals).



#### The Application Layer
This layer consists of the following packages, all within the *Bison.Core* project directory:
* Bison.Core.IServices
* Bison.Core.Services
* Bison.Core.IRepositories
* Bison.Core.DTOs
* Bison.Core.DTOs.Form

The application layer describes what the application does in response to a request. Its services implement use cases by coordinating the domain model entities and accessing data through repository abstractions exposed by the unit-of-work interface. The services depend on these abstractions rather than on the database itself, so the services have no knowledge of how data is stored or retrieved, as this is an infrastructure concern. 

The application behavior is implemented by `Bison.Core.Services`, while `Bison.Core.IServices` defines the service contracts. The services also handle the translation between domain entities and DTOs. An argument could be made that such translation could reside within the repositories immediately after data fetching. However, doing so would violate the *Single Responsibility Principle*, as it is fundamentally the services job to orchestrate and handle pure domain entities exposed by the repositories.

DTOs such as `ObservationDTO` and `CommentDTO` consist of selected data constructed and returned by the services. They are immutable records that include exactly what the UI needs to display the requested information.
Data coming from the UI through forms is received and collected in the form DTOs from `Bison.Core.DTOs.Form`, which contain some validation rules. A service recieves e.g. a `CreateCommentDTO` object and turns it into a domain entity, and hands it to the repository, which in turn stores the domain entity and later commits to the database by call to `unit-of-work`.




#### Infrastructure layer
This layer consist of the following packages, all within the *Bison.Infrastructre* project directory:
* Bison.Infrastructure.Services
* Bison.Infrastructure.Repositories
* Bison.Infrastructure.EFCore
* Bison.Infrastructure.Dafny

The infrastructure layer contains the concrete implementations promised by the core layer, including data acces.

One might ask why implementations of services are split between the core layer and the Infrastructure layer. The decision of what layer a service implementation should live in is based on whetever that implementaion interacts with infrastructure concerns. 
In our case that only applies to`ObservationFilterService` which interacts with dafny and UserdataService which may delete files from our system. This follows Microsofts Guidence for [organizing code](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures). 

The infrastructure layer also contains the Entity framework, databasecontext, dafny and any EF migrations. Data acces is implemented through the repository design pattern which also makes testing much easier. 

As visualized by the package diagram (see [Figure 1.2.1](#1.2.1)), infrastructure depends on the core layer, since infrastructure must know which repositories and service interfaces it has to implement, what the interfaces methods takes as input and what they return.


#### UI Layer<span id="section-1.2.4"></span>
This layer consists of the following packages, split between *Bison.Razor* and *Bison.Tests*:
* Bison.Razor.Pages
* Bison.Razor.Areas.Identity.Pages.Account
* Bison.Tests.UnitTests
* Bison.Tests.Mocks
* Bison.Tests.IntegrationTests
* Bison.Tests.E2E

The UI layer is the entry point and contains what a user sees and interacts with. The test project `Bison.Tests`, is also placed in this outermost layer. Although it is not part of the user interface it needs access to potentially all parts of the codebase and no other projects can depend on it. 

The interaction between the UI Layer and the infrastructure layer should only be performed through interfaces that are defined in the core layer. This is one of onion architectures great strengths as this makes the UI layer dependent only on what the interfaces promise and never on how the infrastructure implements it, which allows for both mocking and easy changing of implementation.

This is shown by the arrow we have from the UI layer to the Core layer, as the UI Layer has to know which interfaces it can call and what objects it should expect to receive(DTO's). 

The arrow between UI layer and infrastructure layer is not a dependency between the pages and the infrastructure but between the other classes in the UI Layer:
1. Program.cs -> infrastructure. Program.cs decides which classes implement the interfaces.
2. DbInitializer -> BisonDBContext. DbInitializer contains the data to be inserted into the database and BisonDBContext has the implementation for inserting persistent data into the database.


`Bison.Tests.UnitTests` tests the services in `Bison.Core.Services` and `Bison.Infrastructure.Services` in isolation. Since services depend on the repository interfaces in `Bison.Core.IRepositories` the package `Bison.Tests.Mocks` provides implementations of these interfaces.

The tests in `Bison.Tests.IntegrationTests` test the repositories found in `Bison.Infrastructure.Repositories`. Because repositories depend on a database context, each test suite creates a `BisonDBContext` configured for an in-memory SQLite database. This in-memory database is seeded with consistent test data by `TestDbInitializer.cs`.


`Bison.Tests.E2E` contains end-to-end tests that use *Playwright* to control a real browser against the web app. These tests require the web     app server to run locally, so a `E2E` launch profile configured in `launchSettings.json` is used. This launch profile sets a new connection-string through the environment variable `ConnectionStrings__DefaultConnection` linking to a separate mocked database `bison-e2e.db`. All end-to-end tests inherit from `MockDatabaseSetup` whose constructor deletes the mocked database, applies migrations again and seeds it again.



### 1.3 Architecture of deployed application

Bison is hosted on Azure's App Service. [Figure 1.3.1](#1.3.1) shows the nodes involved and how they communicate.

![Figure 1.3.1: Deployment diagram for Bison web app](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/Deployment-Diagram.png){#1.3.1 width=100%}

The deployment diagram is shown at the specification level, meaning it shows the types of the nodes rather than concrete instances of such types. It's worth mentioning that multiple clients can communicate with the server.

The client component is the user's web browser which runs on their computer, from there the user can interact with the web app through Azure's App Service over HTTPS. The user might also interact with GitHub, if they choose to register or log in through GitHub's OAuth portal. In that case, the Bison server on Azure also contacts GitHub to retrieve the user's profile information.

The server component is Bison, which is deployed to Azure App Service and runs on the .NET 8 runtime. Bison consists of three projects, `Bison.Core`, `Bison.Infrastructure` and `Bison.Razor`, which are each manifested by an artifact: `Bison.Core.dll`, `Bison.Infrastructure.dll` and `Bison.Razor.dll` respectively. Their responsibilities are described in section [1.2](#section-1.2).

Bison also depends on a SQLite database, which is a single file `Bison.db` stored next to the program files on Azure. It is an artifact that only holds data and therefore does not manifest a component. Since it is a single file, no separate database server is needed.



### 1.4 User activities

To illustrate the use cases and journeys through the Bison application, we made a traditional use case diagram, as well as an activity digram of a user journey.

![Figure 1.4.1: Use case diagram over Authorized and Unauthorized users](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/BisonUseCaseDiagram.png){#1.4.1 width=100%}

Figure [1.4.1](#1.4.1) depicts the general functionality of the program, based on the authentication of the user. On all pages, the user will be able to interact with tabs, that redirect to all available elements. Lines from a user to a use case therefore indicate that the page is available and can be reached directly. 

Regardless of authentication, all users have access to the most significant parts": "Public Observations" and the "Statistics" page. From here, links allow you to navigate to the following:
- "User Timeline" by clicking on a username
- "Observation" by clicking on an observation's text
- "Taxon Filtered Observations" through interacting with the proposed taxon

Users can open "Login" and "Registar" tabs. Both provide the option to log in or register through GitHub. Registering is the simpler interface of the two, simply allowing the user to input valid information, while login has more links. During the login process, you can navigate to the following: "Forgot password", "Resend email confirmation" and of course "Register". 

Becoming an authorized user opens more opportunities for the user and unlocks the full functionality of the application. The new features are:
- Making observations, comments and proposals, contributing to the forum.
- The "My Observations" page, showing your personal user timeline. It is no different in any way, except holding the option to post observations from it.
- The "About me" page, containing all the users contributions, as well as the information tied to the user.
    - Here users are able to delete their own information from the platform.
- The "Logout" page, taking you back to the unauthorized state. 


![Figure 1.4.2: An Activity diagram of a users journey through the app](https://hackmd.io/_uploads/HkC5-lIW7l.png)
{#1.4.2 width=100%}

The diagram above, [Figure 1.4.2](#1.4.2), starts with the initial node, where the user enters the web app at the endpoint `/`. The user is met with the public observations page, where they can navigate through the observations, or browse to some of the other pages. To acces more activities, the user has to log in. If the user does not have an account, they must register first. When logged in the user can "Make Post"(Observation, Comment or Proposal) and "View My Page". This gives acces to two new pages,"My Posts" which shows all the users posts and "About me" which to comply with GDPR shows the personal information the web app has stored about them. The final thing, which limits what the user can do, is "Log off", which of course removes their rights to posting and viewing their About me page. The activity ends when the user closes the window.


### 1.5 Sequence of functionality/calls through *Bison*

The sequence of functionality and calls through Bison is a long pipeline through all three projects that our Bison program consists of.

![Figure 1.5.1: Sequence diagram of a new user entering the web app at "/".](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/NewUserHTTPGetSequence.png){#1.5.1 width=100%}

Each middleware can be summed up as executing some logic, calling the next middleware, awaiting that middleware's response (which can be nested), and performing logic on the response given.

The images in this section show the sequence of functionality/calls for an anonymous user requesting the page located at "/" through HTTP.
1. The HttpsRedirectionMiddleware is responsible for redirecting to the secure protocol HTTPS, which the browser then requests instead. This is called short-circuiting, where a middleware returns a repsonse without calling the next one.
2. The StaticFileMiddleware checks for any files matching "/" stored in the wwwroot folder, but finds no match and continues.
3. The EndpointRoutingMiddleware matches "/" to the matching endpoint, which is stored but not executed yet, as that happens in the EndpointMiddleware.
4. The AuthenticationMiddleware checks for a cookie to identify the user and finds none.
5. The AuthorizationMiddleware makes sure that the user, who in our case is anonymous, has the right permissions to access the endpoint, which it does here.
6. The EndpointMiddleware takes the RouteEndpoint selected by the routing, which in our case is the redirect to /obs.

As explained at the start, the middlewares await a response and are often nested in each other. That response is given by the RouteEndpoint, which gives a response to the EndpointMiddleware, which gives a response to the AuthorizationMiddleware, and so on until the browser receives Location: "/obs" as part of the response.

The sequence of functionality/calls is now nearly the same as the previous steps 1–6, but without an HTTPS redirect and with "/obs" as our endpoint.
The browser receives status code 200 OK and an HTML file alongside it. This HTML file contains 4 references to other files, namely 2 images, a CSS file and secret.js, which need to be requested from Bison.Razor.

The sequence below happens 4 times and is therefore shown as a loop.
1. A GET request for the file is sent with the path matching what is stored in the HTML file. (Browser -> HttpsRedirectionMiddleware)
2. As the request is HTTPS, it passes the HttpsRedirectionMiddleware with no redirection. (HttpsRedirectionMiddleware -> StaticFileMiddleware)
3. The StaticFileMiddleware finds the file in the wwwroot folder and returns 200 OK and the file to the HttpsRedirectionMiddleware, which returns it to the browser.

Bison short-circuits at the StaticFileMiddleware and does not run the rest of the code, as it has found what it needs and returns it.


![Figure 1.5.2: Sequence diagram of the navigation between Azure and our internal program.](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/AzureNavigationSequence.png){#1.5.2 width=100%}

The previous [figure 1.5.1](#1.5.1) primarily visualizes the steps through our program, but leaves out details regarding the communication with Azure. This diagram expands on those steps, split into 3 segments: "Initial Redirection", "Internal Azure Request" and "Internal Azure Response".

1. Initial Redirection shows the forwarding of context when the user first enters the site. The user opens the browser with an Azure URL, forwarding the HTTP GET request to the Azure FrontEnd. From here, it forwards the request to the service, creating the context and passing the ball to our Bison.Razor. Before reaching the HttpsRedirectionMiddleware shown in the previous diagram [figure 1.5.1](#1.5.1), we pass the ExceptionHandlerMiddleware and the HstsMiddleware. The redirection response is then sent back through each middleware all the way to the browser, which makes a new call using HTTPS.
2. Internal Azure Request is performed on all information-forwarding chains in the previous diagram. It takes the information from the browser, runs it through the Azure App frontend and service, passes through the ExceptionHandlerMiddleware and the HstsMiddleware in Bison.Razor, and lands at the HttpsRedirectionMiddleware. Before responding to the browser, the message will be forwarded through the rest of the chain, depicted in the previous and next diagrams.
3. Internal Azure Response is a simple chain of responses passing through the Bison.Razor and Azure App entities, responding to the browser at the end.

Look for references in [figure 1.5.1](#1.5.1) to pinpoint the exact location of each process.


![Figure 1.5.3: Sequence diagram of functionality calls between Razor, Core and Infrastructure.](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/BisonPublicPageSequence.png){#1.5.3 width=100%}

The sequence diagram in [figure 1.5.3](#1.5.3) is a detailed explanation of the short Bison lifeline in [figure 1.5.1](#1.5.1). The diagram depicts the sequence of calls through Bison's projects: ".Razor", ".Core" and ".Infrastructure". Each lifeline within the projects is responsible for a key part of the functionality and is called to perform its part of the chain. Continuing from [figure 1.5.1](#1.5.1), we left off with a call to the "PageActionInvoker". This starts the sequence:

1. PageActionInvoker calls the ServiceProvider to get a model for the Public page.
2. PublicModel receives the call that responds to the GET request, triggering the retrieval and mapping of the data.
3. PublicModel calls "GetTaxonOptions" and later "GetObservationsByTaxonAndPage", which forward the chain through the service layer, then the repository layer, to finally reach and query the SQLite database. Both processes will be requested from the service, which gets the repository from the UnitOfWork. The repository uses the database context to query the database, handing the result back to the service either translated into "Data Transfer Objects" or ready to be transferred. Finally, the service returns the list of Data Transfer Objects to the PublicModel.
4. The PublicModel notifies the PageActionInvoker that the chain of calls is complete and ready to render.
5. The RazorView is then requested to render the fitting pages with the PublicModel format. This is then internally processed and constructed through partials to fit the context of the user. Finally, the pages are returned as HTML.
6. The ASP.NET middleware receives a 200 OK status code along with the content.
7. When the request is finished, ASP.NET Core gets rid of the request's service scope. This completes the response in [figure 1.5.1](#1.5.1).


### 1.6 Own Feature

##### About the feature
We decided to implement a statistics page showing the observation coverage of each taxon. It lets users see how many or how few observations exist per taxon in the web app. Statistics give users a purpose, such as hunting for unique taxa, as well as an overview of all observations.

"The statistics page will from now on be referred to as stats."

The stats adds an element of [gamification](https://www.techtarget.com/news/What-is-gamification-How-it-works-and-how-to-use-it/849219/) and gives users a reason to return to the app. We also discussed whether taxon that have not been observed in our app should be shown. We decided to include them, since gamification works best when users have a target: an unobserved taxon is a goal waiting to be found. 

#### Development process for stats

The development process for stats follows the structure shown in [Figure 2.2.2](#2.2.2)

1. We started out by brainstorming what features could be made. Because we have worked on different features in the project, it was a discussion that the whole group took part in. Stats was chosen because it could give users something to return to.
2. The issue got created with a board to-do list.
- Make a new page for stats.
- The stats should be about the occurrence of birds.
- The occurrence is measured from the observations.
- Would be nice to have a order for the stats
These were the requirements for stats, and each was checked off when it was met.
3. Then a branch was created out of our main branch, because main already met all the requirements for getting the information we needed for the stats. Main is also the branch stats has to be merged into.
4. The next step is committing the code. For this, there are some precautions that should be taken:
- A commit should only involve the issue.
- A commit should be made when an important step is completed.
- The commit message should follow the Conventional Commit from lecture 1.

Because multiple people were working on the same branch `git pull` and `git fetch` were nesserary to ensure updates from other developers.
Other features were made simultaneously with stats, so rebases had to be made when fitted.

5. When the requirements were met, a pull request was made. Stats did not come with any changes that interrupted our flows, so the PR message was not descriptive.

6. The pull request is then open for the group to see, and the CI script runs to make sure no errors occur. The pull request is built and tested before it can be merged. Stats got some comments about issues, which the developers resolved by recommitting, and the reviewer approved. There were no conflicts with the main branch.

7. After the pull request is resolved, a merge into main is performed. Because of the workflow, the issue is closed automatically. This is also when the CD scripts run, and the new main can be published to our Azure.

##### How stats fits into the existing code

The stats feature follows the same layered pattern as the existing features, and it reuses parts of them.

**Repository:** We added the method `GetSightingCountsByTaxon()` to `IObservationRepository` and implemented it in `ObservationRepository`. It groups the observations by `Taxon.dwc_TaxonID` and returns the number of sightings per taxon in a dictionary mapping taxon to count. 

**Service:** In`TaxonService` we added the method `GetTaxonStats()` which fetches the counts of taxons from `unitOfWork.observationRepo`. It reuses the existing `GetTaxonOptions()`, this is how taxa with zero sightings are included, as they are not mapped in the counts dictionary. The result is mapped to a new `TaxonStatDTO` sorted by count (descending).

**Page:** `StatsModel`, which inherits from PageModel, receives `ITaxonService` through dependency injection. When page is visited `GetTaxonStats()` is called on the service. Then the total amount of sightings is saved such each taxon's make up of the total can be displayed by call to `Percent()`.

No existing code had to be rewritten, which is also why stats did not conflict with other ongoing features developed at the same time.



##### Interactions with other features
Stats interacts with several of our existing features, those features are listed below:

- **Taxon filter:** Stats used taxon filter so that on the page by clicking a taxon, the taxon can be navigated to to see all its observations.
- **Observations created and deleted**: The count of the taxons are renewed every time the page is loaded, because our `ObservationRepository` fetches the data from our database. Every time an observation is created or deleted the database is updated and such stats stays up to date. If a user were to delete their account but anonymize its observations, the taxon stat would remain.
- **Access for all users:** Observations and filtered taxa are visible to everyone, including users who are not logged in. Stats is therefore also accessible to all users.



#### Tests

End-to-end tests with `Playwright`. Since the statistics page is a new, self-contained page, E2E testing was the most fitting approach. It let's us verify how the new page fits together with the rest of the application. Some of the tests are navigations tests, which is structered from our other end-to-end to match integration.

The other end-to-end tests is with authentication and authorization. The tests checked that opening the page as both an unauthorized (anonymous) user and an authorized (logged-in) user, and verify that both can access it and that the result is identical for the two.

Integration tests checked if `GetSightingCountsByTaxon()` got the correct amount of taxons with the repository fetching data from self made database.

The Unit testing covered, for at taxon the count is correct, for a stat the information/arguments is correct, the taxons is ordered by count desending order and lastly the stats are counted by author assending order.

## 2 Process

### 2.1 Build, test, release, and deployment <span id="section-2.1"></span>


Bison has three GitHub Actions workflows:
* `BuildAndTest.yml` - Standard CI script used to build and test after every push to ensure code quality and catch errors.
* `BuildEXE.yml` - Release pipeline used to compile, package and publish executables. 
* `Build and deploy ASP.Net Core app to Azure Web App - bdsagroup13bison.yml` - CD pipeline that automatically builds web-app and deploys it to Azure.

An activity diagrams illustrating `BuildEXE.yml` and `Build and deploy ASP.Net Core app to Azure Web App - bdsagroup13bison.yml`  workflows can be found below. `BuildAndTest.yml` has been left out due to the other workflows containing the same build and test steps, but with extra jobs like *release* and *deploy*.

#### Release workflow:

![Figure 2.1.1: Activity diagram displaying release workflow](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/Release-Activity-Diagram.png){#2.1.1 width=100%}


#### Deployment workflow:

![Figure 2.1.2: Activity diagram displaying deployment workflow](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/Deployment-Activity-Diagram.jpg){#2.1.2 width=100%}


#### How Bison is built, tested, released and deployed

**Built:** The application is built with `dotnet build` on a GitHub-hosted Ubuntu runner using .NET 8. Before the build, Z3 is installed such that the Dafny filter code can be verified and then compiled to C#.

**Tested:** All tests, including the end-to-end tests, run automatically in the pipeline. for the end-to-end tests, the web app is started with the E2E launch profile (see section [1.2 UI Layer](#section-1.2.4)). If a test fails, the pipeline stops.

**Released:** When a version tag such as `v1.0.0` is pushed, the application is published for five platforms, zipped, and attached to a GitHub Release (see [Figure 2.1.1](#2.1.1))

**Deployed:** When changes are pushed to the `deployment-branch` branch, the tested build is uploaded as an artifact, deployed to Azure App Service and verified to be deployed by requesting the app's `/obs` endpoint. (see [Figure 2.1.2](#2.1.2)). 

Every workflow builds the code, verifies the Dafny filter code, runs the tests and stops if anything fails along the way then:

* **Release-workflow:** Publishes zipped executables for five platforms to a GitHub release.
* **Deployment-workflow:** Deploys the tested build to Azure Web Service.






### 2.2 Team work


![Figure 2.2.1: The project board right before hand-in](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/Project-board-Before-Handin.png){#2.2.1 width=100%}


[Figure 2.2.1](#2.2.1) shows our project board on GitHub right before hand-in. The following tasks are unresolved:
* **#118:** As a user, I don't want to see observation that don't belong. This was marked as optional and was not started.
* **#173:** Refactor `MockDatabaseSetup`, which has grown large. This was marked optional and was not started.

The following functionality is also incomplete, although it does not have an issue on the board:

* **Forgot password and resend email confirmation:** Both links are shown on the login page, since they are part of the default ASP.NET Core Identity UI. However, no email sender is configured in Bison, so no emails are sent and neither feature works. This also means, that the account confirmation link after registration is shown directly on the page, instead of being sent by email.

As far as we are aware, there are no mandatory features missing, meaning that our project is complete. We had a feature in our heads that would have been nice to have alongside the others, that issue #118 describes.


![Figure 2.2.2: Activity diagram showing the flow from a new issue until it is merged into main](https://raw.githubusercontent.com/ITU-BDSA2026-GROUP13/Bison/refs/heads/docs/docs/images/Issue-to-Merge.png){#2.2.2 width=100%}

[Figure 2.2.2](#2.2.2) shows how a task moves from an issue to the main branch. New features are created as issues from our feature request template, which describes the task as a user story with acceptance criteria and a definition of done. New issues are added to the project board automatically with the status "Todo".

The developer who takes the issue assigns themselves and creates a branch from it. The branch is named after the issue number and title, e.g. `176-fix-add-taxon-name-to-observationdetail-page`. Every push to the branch triggers our build and test workflow (see section [2.1](#section-2.1)).

When the work is done, the developer opens a pull request that links the issue, which moves it to "In progress" on the board. Another group member then reviews the code. If changes are requested, the developer continues on the same branch. Once the pull request is approved and all checks pass, it is merged into main. This closes the issue automatically and moves it to "Done". 

This workflow aims to direct itself toward trunk based development, by primarily working on single features branching from main, and keeping them as short-lived as possible. It differs by abstaining from the extreme 1 day branches, and few instances of branches off branches. 
 
### 2.3 How to make *Bison* work locally <span id="section-2.3"></span>
**Prerequisites:** .NET 8 SDK, git, terminal of choice and an internet browser.

#### Retrieve program files
Start by opening your terminal, then change into a directory, where you want the program files. When ready, run the following code in your terminal.
```bash
git clone https://github.com/ITU-BDSA2026-GROUP13/Bison.git
```

#### Run the program
When the clone is complete, the program can be run with the following commands:
```bash
cd Bison/src/Bison.Razor
dotnet run -lp https
```

When the terminal lists two URLs, one can either click one of them, or open their browser and type [https://localhost:7102](https://localhost:7102).

Here the browser might call the site "not secure", which one must bypass by clicking something along the lines of "continue anyway" or "continue to localhost".

#### [Optional] GitHub

To be able to register and log in with GitHub, a few additional steps must be taken.

##### Create a GitHub OAuth app

1. Go to github.com and navigate to Settings → Developer settings → OAuth Apps → New OAuth App.
2. Enter the following:
   - Application name: any name
   - Homepage URL: `https://localhost:7102`
   - Authorization callback URL: `https://localhost:7102/signin-github`
3. Press Register application and save the client ID someplace.
4. Press Generate a new client secret and save the secret.

The URLs differ from the ones in section 2.4, since the program runs with the https launch profile here instead of the E2E profile.

##### Add the client ID and client secret

Stop the running program, then run the following from `src/Bison.Razor`:

```bash
dotnet user-secrets set "Authentication:GitHub:ClientId" "<your client id>"
dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<your client secret>"
```

The secrets are stored on your own computer, not in the repository.

##### Run the program again

```bash
dotnet run -lp https
```

Go to https://localhost:7102 again. The Login and Register pages now show a GitHub button.




### 2.4 How to run test suite locally
Prerequisites: .NET 8 SDK, powershell and playwright browser(Which will be installed during the setup), having cloned the program (see [section 2.3](#section-2.3)).

#### Build the solution 
Start by navigating to the test directory (from program root):
```bash
cd test/Bison.Tests
```
Then run the following 2 commands in the terminal:
```bash
dotnet restore
dotnet build
```
#### Install the playwright browser
From `test/Bison.Tests`, install PowerShell (if needed) and the Playwright browsers:

Mac
```powershel
brew install --cask powershell
pwsh bin/Debug/net8.0/playwright.ps1 install
```
Windows 
```Powershell 
winget install Microsoft.PowerShell
pwsh bin/Debug/net8.0/playwright.ps1 install
```

Linux
```
pwsh bin/Debug/net8.0/playwright.ps1 install --with-deps
```

#### [Optional] GITHUB
For being able to run GitHub related tests a few additional steps must be taken

##### Create a GitHub OAuth app 
Go to github.com and navigate the following:
Settings -> Developer Settings -> OAuth Apps - New OAth Apps
Enter the following
Application name: any name 
Homepage URL: http://localhost:5274
Authorization callback URL: http://localhost:5274/signin-github
And press registar application.
Save the Client Id some place.
Press Generate a new client secret and save the secret.

The URLs differ from the ones in section [2.3](#section-2.3), since the tests run against the E2E launch profile (http://localhost:5274) instead of the https profile.

##### Adding a clientID and ClientSecret
Run the following 2 code blocks from src/Bison.Razor:
```
dotnet user-secrets set "Authentication:GitHub:ClientId" "<your client id>"

dotnet user-secrets set "Authentication:GitHub:ClientSecret" "<your client secret>
```

And it should work.

#### Start server
To run the E2E test the local server needs to be run in another terminal
Run it with: 
```Powershell
cd src/Bison.Razor
dotnet run --launch-profile E2E
```
When the server is fully up and running, one can continue to the next step.

#### Run the tests
Return to your first terminal, and run this command:
```bash
dotnet test --filter "Category!=GitHub"
```
The filter passes the tests that depended on the OAuth app automatically, since it is not a part of the program unless OAuth is set up.


If one decided to create the GitHub OAuth app, it is possible to run the tests with the following command, and still see that they all pass:
```bash
dotnet test
```

#### What is run
The test suites contain:

* **Unit test**: Test functionality in isolation. Used for testing services, often with repositories being mocked using Moq.

* **Integration test**: Test 2 or more parts of the code together, such that how different pieces integrate with each other is tested. Used for testing repositories and EF Core against in memory SQLite Database containing fabricated data.

* **Endpoint tests**: Making http requests to the app and asserting getting the correct status codes.

* **End to end**: Test that what we expect to find in the webapp GUI is present and navigates as expected. Done through playwright and a real browser.

## 3 Ethics

### 3.1 License
For the project, MIT license has been choosen for a few reasons:
The project makes use of ASP.NET Core, EF Core and the Dafny runtime, all of which are under the MIT license. 
The MIT license is also very common in .NET ecosystems and as such, is natural for our project.

### 3.2 LLMs, ChatGPT, CoPilot, and others
We have used two LLMs in the project, Claude and GitHub Copilot.
Throughout the project LLMs have mainly been used as a tutor. These instances happened when tackling problems which we did not fully grasp or struggle too much with.
The following commits are examples of these cases:
* [commit 9bfdeaa](https://github.com/ITU-BDSA2026-GROUP13/Bison/commit/9bfdeaa)
* [commit 1894a85](https://github.com/ITU-BDSA2026-GROUP13/Bison/commit/1894a85)

More have transpired during the project.

Besides being used as a totur, LLMs were occationally used to generate code. As a group, we decided that code generated by a LLM was only acceptable when:
* The code needed was simple and fully understood, but very long or time consuming to write.
* Research on how to do something brought the programmer no closer to a result that was fucntional.

The following are two examples were code was generated for use:
* [commit f5f528a](https://github.com/ITU-BDSA2026-GROUP13/Bison/commit/f5f528a)
* [commit 1894a85](https://github.com/ITU-BDSA2026-GROUP13/Bison/commit/1894a85)

Early in the development process, the group was not aware of co-authoring LLMs, so there might also be instances of generated code before halfway through September. No group member recalls significant use like the examples above, from that timeperiod.

To validate generated code, it was either read and approved by ourselves, or implemented in the program to be tested/checked, if the code functioned. If someone was in doubt about the quality of the code and could be used in the context it was needed, we checked with someone else from the project group.

LLMs have in general been a good tool used throughout the development proccess. Even though LLMs have been a good tool, we acknowledge that one might fall victim to the ease of use. LLMs are very good at coding, since a big part of the data they are trained on is code.

In most cases, LLMs sped up the development proccess, since they were mainly used to understand concepts or syntax, that one might not have understood fully prior to conversing with a LLM. LLMs also make it possible to get something that resembles that of a conversation with a TA, when the TA's are not avaliable, which is benificial when working in odd hours.