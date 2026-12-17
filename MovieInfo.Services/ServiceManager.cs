using MovieInfo.Service.Contracts;
using System;

namespace MovieInfo.Services
{
    public sealed class ServiceManager(
        Lazy<IMovieService> movieService,
        Lazy<IActorService> actorService,
        Lazy<IReviewService> reviewService,
        Lazy<IReportService> reportService,
        Lazy<IAuthService> authService) : IServiceManager
    {
        public IMovieService Movies => movieService.Value;
        public IActorService Actors => actorService.Value;
        public IReviewService Reviews => reviewService.Value;
        public IReportService Reports => reportService.Value;
        public IAuthService AuthService => authService.Value;
    }
}