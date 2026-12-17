namespace MovieInfo.Service.Contracts;

public interface IServiceManager
{
    IMovieService Movies { get; }
    IActorService Actors { get; }
    IReviewService Reviews { get; }
    IReportService Reports { get; }
    IAuthService AuthService { get; }
}
