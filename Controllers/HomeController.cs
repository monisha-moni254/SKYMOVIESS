using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SKYMOVIESS.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace SKYMOVIESS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly MovieDbContext context;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;

        public int MovieId { get; private set; }

        public HomeController(ILogger<HomeController> logger, SignInManager<ApplicationUser> signInManager,
            MovieDbContext context, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            this.signInManager = signInManager;
            this.context = context;
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Login(string? ReturnUrl = null)
        {

            ViewData["ReturnUrl"] = ReturnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model, string? ReturnUrl = null)
        {
                        
            if (ModelState.IsValid)
            {
               
                var user = new ApplicationUser
                {
                    UserName = model.UserName,
                    Password = model.Password
                };
                if (user != null)
                {
                    var result = await signInManager.PasswordSignInAsync(model.UserName, model.Password,
                        isPersistent: false, false);


                    if (result.Succeeded)
                    {
                        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                        {
                            return Redirect(ReturnUrl); 
                        }
                        else
                            return RedirectToAction("Index");
                    }

                }

            }
            _logger.LogInformation("Model stste invalid");
            return View(model);
        }


        public async Task<IActionResult> SignOut()
        {
            await signInManager.SignOutAsync();


            
            return RedirectToAction("Index");
        }




        public async Task<IActionResult> Index()
        {

            
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminUserName = "ADMIN";
            string adminPassword = "Admin123@";
            var adminuser = new ApplicationUser
            {
                UserName = adminUserName,
                Password = adminPassword
            };
            
            var result = await userManager.CreateAsync(adminuser, adminPassword);
            foreach (var error in result.Errors)
            {
                _logger.LogError(error.Description);
            }
                      if (result.Succeeded) { await userManager.AddToRoleAsync(adminuser, "ADMIN"); }
           
            var movieviewlist = new List<MovieListViewModel>();
            var movieslist = context.Movies.ToList();
            foreach (var movie in movieslist)
            {
                var newmovie = new MovieListViewModel();
                newmovie.MovieId = movie.MovieId;
                newmovie.MovieName = movie.MovieName;
                newmovie.Language = movie.Language;
                newmovie.Genre = movie.Genre;
                movieviewlist.Add(newmovie);
            }
            return View(movieviewlist);
        }

        [HttpGet]
        public IActionResult Book(int movieid)
        {
            MovieDetail? movie = context.Movies.Find(movieid);
            if (movie != null)
            {

                var shows=movie.ShowsList;
                if (shows is  null )
                {
                    return RedirectToAction("NotPresent",new { description = "Currently there are no shows available" });
                }


                else
                {
                    _logger.LogInformation("in second");
                    var item = new BookViewModel();

                    item.MovieId = movie.MovieId;
                    item.MovieName = movie.MovieName;
                    item.Shows = context.Shows1.Where(i => i.MovieId == movieid).ToList();

                    return View(item);
                }
            }

            return Content("Movie not present", "text/plain");
        }

        public IActionResult NotPresent(string description)
        {
            ViewData["description"] = description;
            return View();

        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Book(BookViewModel model, string? returnUrl = null)
        {
                       
            if (ModelState.IsValid)
            {
                var user = await userManager.GetUserAsync(User);
                var newbooking = new Booking
                {
                    MovieName = model.MovieName,
                    Show = model.Show,
                    NoOfTickets = model.NoOfTickets,
                    UserName = user.UserName,
                    MovieId = model.MovieId,
                    ApplicationUserId = user.Id
                };

                var selectedshow = context.Shows1.Single(i => (i.MovieId == model.MovieId && i.ShowDateTime == model.Show));
                if (selectedshow.TicketsAvailable > model.NoOfTickets)
                {
                    selectedshow.TicketsAvailable = selectedshow.TicketsAvailable - model.NoOfTickets;
                    context.Bookings.Add(newbooking);
                    context.SaveChanges();
                    //   _logger.LogInformation("booking added");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("Key", "No of tickets not available");
                }



            }
            //  _logger.LogInformation("booking not added");

            return View(model);
        }





        public IActionResult Profile()
        {
            return View();
        }


        [HttpGet]
        public IActionResult EditUserProfile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditUserProfile(ApplicationUser user)
        {
            var curruser = await userManager.GetUserAsync(User);

            curruser.UserName = user.UserName;
            curruser.Password = user.Password;
            context.SaveChanges();
            return RedirectToAction("Profile");
        }


        [HttpGet]
        public IActionResult DeleteUserProfile()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUserProfile(ApplicationUser user)
        {
            _logger.LogInformation("inside delete");
            var curruser = await userManager.GetUserAsync(User);
            await signInManager.SignOutAsync();
            await userManager.DeleteAsync(curruser);
            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> DisplayBookings()
        {
            var curruser = await userManager.GetUserAsync(User);
            var bookings = context.Bookings.Where(i => i.UserName == curruser.UserName).ToList();
            if (bookings.Count!=0)
            {
               
                return View(bookings);
            }
            else
            {
                
                return RedirectToAction("NotPresent", new { description = "No bookings" });
            }

        }


        [HttpGet]
        public IActionResult EditBooking(int BookingId)
        {

            var selectedbooking = context.Bookings.FirstOrDefault(i => i.BookingId == BookingId);
            var model = new EditBookingViewModel();
            model.BookingId = selectedbooking.BookingId;
            model.MovieName = selectedbooking.MovieName;
            model.Show = selectedbooking.Show;
            model.NoOfTickets = selectedbooking.NoOfTickets;

            var movie = context.Movies.Where(i => i.MovieName == selectedbooking.MovieName).Single();
            model.AvailableShows = context.Shows1.Where(i => i.MovieId == movie.MovieId).ToList();

            model.MovieId = movie.MovieId;
            //var show1 = context.Shows.First(i => (i.MovieDetails == movie) && (i.ShowDateTime == selectedbooking.Show));
           // model.ShowId = show1.ShowId;

            return View(model);
        }


        [HttpPost]
        public IActionResult EditBooking(EditBookingViewModel model)
        {

            var booking = context.Bookings.First(i => i.BookingId == model.BookingId);
            booking.Show = model.Show;

            var tobechangedshow = context.Shows1.First(i => i.ShowId == model.PrevShowId);
            tobechangedshow.TicketsAvailable = tobechangedshow.TicketsAvailable + model.PrevNoOfTickets;


            var selectedshow = context.Shows1.Single(i => (i.MovieId == model.MovieId && i.ShowDateTime == model.Show));
            if (selectedshow.TicketsAvailable > model.NoOfTickets)
            {
                selectedshow.TicketsAvailable = selectedshow.TicketsAvailable - model.NoOfTickets;
                booking.NoOfTickets = model.NoOfTickets;
            }

            context.SaveChanges();
            return RedirectToAction("DisplayBookings");
        }




        public IActionResult DeleteBooking(int BookingId)
        {



            var selectedbooking = context.Bookings.First(i => i.BookingId == BookingId);
            context.Bookings.Remove(selectedbooking);

            // var selectedshow = context.Shows.Single(i => (i.MovieName == selectedbooking.MovieName && i.ShowDateTime == model.Show));


            context.SaveChanges();

            return RedirectToAction("DisplayBookings");

        }



        public IActionResult GetUsers()
        {
            var userslist = userManager.Users.ToList();


            return View(userslist);
        }

        public async Task<IActionResult> RemoveUser(string UserId)
        {
            var user=await userManager.FindByIdAsync(UserId);

            var result=await userManager.DeleteAsync(user);

            return RedirectToAction("GetUsers");
        }


        public IActionResult GetBookings(string userid)
        {

            var bookings = context.Bookings.Where(i => i.ApplicationUserId == userid).ToList();

            return View(bookings);
        }

        public IActionResult RemoveBooking(int bookingId)
        {

            var booking = context.Bookings.Find(bookingId);
            if(booking is not null)
            context.Bookings.Remove(booking);
            context.SaveChanges();
            return RedirectToAction("GetBookings");
        }


        public IActionResult GetMoviesList()
        {
            var movieslist = context.Movies.ToList();
            return View(movieslist);
        }

        public IActionResult GetShows(int MovieId)
        {

            ViewData["MovieId"] = MovieId;

            var movieslistwithshows = (from m in context.Movies
                                       join s in context.Shows1 on m.MovieId equals s.MovieId
                                       where m.MovieId == MovieId
                                       select new GetMoviesWithShowsModel()
                                       {
                                           MovieId = m.MovieId,
                                           MovieName = m.MovieName,
                                           Language = m.Language,
                                           Genre = m.Genre,
                                           ShowId = s.ShowId,
                                           ShowDateTime = s.ShowDateTime,
                                           TicketsAvailable = s.TicketsAvailable
                                       }).ToList();

           

            return View(movieslistwithshows);
        }


        public IActionResult DeleteMovie(int MovieId)
        {
            var movie = context.Movies.Find(MovieId);
            if (movie != null)
            {
                context.Movies.Remove(movie);
                context.SaveChanges();
            }

            return RedirectToAction("GetMoviesList");


        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }


        [HttpPost]
        public IActionResult AddMovie(MovieDetail model)
        {
            var newmovie = new MovieDetail
            {
                MovieName = model.MovieName,
                Language = model.Language,
                Genre = model.Genre
            };
            context.Movies.Add(newmovie);
            context.SaveChanges();
            return RedirectToAction("GetMoviesList");
        }

        [HttpGet]
        public IActionResult AddShow(int MovieId)
        {
            ViewData["MovieId"] = MovieId;
           
            return View();
        }

        [HttpPost]
        public IActionResult AddShow(Show model)
        {


            Show newshow = new Show
            {
                ShowDateTime = model.ShowDateTime,
                MovieId = (int)model.MovieId,
                TicketsAvailable = 50
            };

            //var query=
                context.Shows1.Add(newshow);
            //if (query is not null)
            //{
            //    var sql = query.ToQueryString();
            //    _logger.LogInformation(sql);
            //}
            
            context.SaveChanges();

            return RedirectToAction("GetShows");
        }


        public async Task<IActionResult> DeleteMovieShowsAdmin(int ShowId)
        {
            var tobedelshow=context.Shows1.Where(i => i.ShowId == ShowId).First();
            context.Remove(tobedelshow);
            await context.SaveChangesAsync();
            return RedirectToAction("GetShows");

        }


        public IActionResult EditMovieShowsAdmin(int ShowId)
        {
            var selectedshow = context.Shows1.Where(i => i.ShowId == ShowId).First();
            var tobeedited = new Show
            {
                ShowId = selectedshow.ShowId,
                ShowDateTime = selectedshow.ShowDateTime,
                TicketsAvailable = selectedshow.TicketsAvailable,
                MovieId=selectedshow.MovieId
            };
            return View(tobeedited);

        }

        [HttpPost]
        public IActionResult EditMovieShowsAdmin(Show model)
        {
            var tobeeditedshow = context.Shows1.Where(i => i.ShowId == model.ShowId).First();
            tobeeditedshow.ShowDateTime = model.ShowDateTime;
            tobeeditedshow.TicketsAvailable = model.TicketsAvailable;
            context.SaveChanges();
            return RedirectToAction("GetShows", new {MovieId=model.MovieId});
        }



    }
}