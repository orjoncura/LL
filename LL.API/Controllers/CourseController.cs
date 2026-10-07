using System.Security.Claims;
using LL.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using LL.Core.Interfaces.Extensions;
using LL.Core.Interfaces.Repositories;
using LL.Core.Interfaces.Services;
using LL.Core.Model.DataTransferObjects;
using LL.Core.Models.Arguments;
using LL.Core.Models.ViewModels;

namespace LL.API.Controllers
{
    /// <response code="401">Either your security token is invalid or your permissions do not allow the requested action.</response>
    /// <response code="500">There is a bug in the system somewhere.</response>
    [ApiController]
    [Route("[controller]")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public class CourseController(
        ICourseService courseService, 
        ICourseRepository courseRepository,
        IModuleRepository  moduleRepository,
        IWordRepository wordRepository,
        IExerciseRepository exerciseRepository,
        IWordDifficultyRepository wordDifficultyRepository,
        IAppMonitoringService appMonitoringService) : BaseController
    {
        private int ActorId =>
            int.TryParse(User.FindFirstValue("UserId"), out var userId)
                ? userId
                : (int)UserEnum.Admin;

        /// <summary>
        /// Pass a languageId to get a list of keywords 
        /// </summary>
        /// <param name="languageId">LanguageIdFrom (Input language)</param>
        /// <param name="importance">The importance level of the words we are looking for/param>
        /// <response code="200">A list of keywords for the selected language</response>
        [HttpGet("GetKeyWords")]
        [ProducesResponseType(typeof(List<WordViewModel>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetKeyWords([FromQuery] int languageId)
        {
            try
            {
                return Ok(await courseService.GetKeyWords(languageId, ActorId));
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();
                
                exceptionData["languageId"] = languageId;

                appMonitoringService.ExportError(ex, exceptionData);
                
                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Create a course and return its id. Sentence groups and exercises are created by the following calls.
        /// </summary>
        /// <param name="courseRequest">Contains text, LanguageIdFrom (Input language) and languageIdTo (the language the words will be translated to)</param>
        /// <response code="200">The new course id</response>
        [HttpPost("Create")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public async Task<ActionResult> Create([FromBody] CourseRequestModel courseRequest)
        {
            try
            {
                var courseId = await courseService.CreateCourse(courseRequest, UserId);
                if (string.IsNullOrWhiteSpace(courseId))
                    return BadRequest();

                // A bare string is written as text/plain, which the client cannot JSON-parse,
                // so course creation looks successful and GetSentenceGroups is never called.
                return new JsonResult(courseId);
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();

                if (courseRequest != null)
                {
                    exceptionData["Text"] = courseRequest.Text;
                    exceptionData["LanguageIdFrom"] = courseRequest.LanguageFromId;
                    exceptionData["LanguageIdTo"] = courseRequest.LanguageToId;
                }

                appMonitoringService.ExportError(ex, exceptionData);
                
                return ErrorStatusCode;
            }
        }

        /// <summary>
        /// Split a course into sentence groups.
        /// </summary>
        /// <param name="courseId">Encrypted id of the course</param>
        /// <response code="200">The sentence groups for the course</response>
        [HttpGet("GetSentenceGroups")]
        [ProducesResponseType(typeof(SentenceGroupsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult GetSentenceGroups([FromQuery] string courseId)
        {
            try
            {
                var groups = courseService.GetSentenceGroups(courseId, UserId);
                if (groups == null)
                    return NotFound();

                return Ok(groups);
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();
                exceptionData["courseId"] = courseId;
                appMonitoringService.ExportError(ex, exceptionData);
                return ErrorStatusCode;
            }
        }

        /// <summary>
        /// Create the modules for one sentence group.
        /// </summary>
        /// <response code="200">The modules created for this group</response>
        [HttpPost("CreateModules")]
        [ProducesResponseType(typeof(List<CreatedModuleViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> CreateModules([FromBody] CreateModulesRequest request)
        {
            try
            {
                var modules = await courseService.CreateModules(request, UserId);
                if (modules == null)
                    return NotFound();

                return Ok(modules);
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();
                if (request != null)
                    exceptionData["courseId"] = request.CourseId;

                appMonitoringService.ExportError(ex, exceptionData);
                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Pass the Id of a course to get exercises for the selected course.
        /// </summary>
        /// <param name="moduleId">Id of the selected module</param>
        /// <response code="200">The new exercises</response>
        [HttpGet("GetExercisesByModuleId")]
        [ProducesResponseType(typeof(List<ExerciseViewModel>), StatusCodes.Status200OK)]
        public ActionResult GetExercisesByModuleId([FromQuery] string moduleId)
        {
            try
            {
                return Ok(exerciseRepository.GetByModuleId(moduleId));
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();

                exceptionData["moduleId"] = moduleId;

                appMonitoringService.ExportError(ex, exceptionData);
                
                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Get a paged list of courses by the userId found in the claims of the user.
        /// </summary>
        /// <param name="skip">Number of courses to skip</param>
        /// <param name="take">Number of courses to return (max 50)</param>
        /// <param name="search">Optional course title filter</param>
        /// <response code="200">A page of courses</response>
        [HttpGet("GetCourses")]
        [ProducesResponseType(typeof(CoursesPageViewModel), StatusCodes.Status200OK)]
        public ActionResult GetCourses([FromQuery] int skip = 0, [FromQuery] int take = 5, [FromQuery] string? search = null)
        {
            try
            {
                if (skip < 0)
                    skip = 0;
                if (take < 1)
                    take = 1;
                if (take > 50)
                    take = 50;

                return Ok(courseRepository.GetCoursesByUserId(UserId, skip, take, search));
            }
            catch (Exception ex)
            {
                appMonitoringService.ExportError(ex);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Get one course for the signed-in user.
        /// </summary>
        /// <param name="courseId">Encrypted id of the selected course</param>
        /// <response code="200">The course</response>
        /// <response code="404">The course does not exist for this user</response>
        [HttpGet("GetCourseById")]
        [ProducesResponseType(typeof(CourseViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult GetCourseById([FromQuery] string courseId)
        {
            try
            {
                var course = courseRepository.GetByIdForUser(courseId, UserId);
                if (course == null)
                    return NotFound();

                return Ok(course);
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();
                exceptionData["courseId"] = courseId;

                appMonitoringService.ExportError(ex, exceptionData);

                return ErrorStatusCode;
            }
        }

        /// <summary>
        /// Get all the modules of a course by course id.
        /// </summary>
        /// <response code="200">The list of courses</response>
        /// <param name="courseId">Id of the selected course</param>
        [HttpGet("GetModulesByCourseId")]
        [ProducesResponseType(typeof(List<ModuleViewModel>), StatusCodes.Status200OK)]
        public ActionResult GetModulesByCourseId(string courseId)
        {
            try
            {       
                return Ok(moduleRepository.GetByCourseId(courseId));
            }
            catch (Exception ex)
            {
                appMonitoringService.ExportError(ex);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Mark module as complete and activate next module.
        /// </summary>
        /// <param name="moduleId">Id of the selected module</param>
        /// <response code="200">The list of courses</response>
        [HttpPatch("MarkModuleAsComplete")]
        [ProducesResponseType(typeof(List<ModuleViewModel>), StatusCodes.Status200OK)]
        public ActionResult MarkModuleAsComplete(string moduleId)
        {
            try
            {       
                return Ok(moduleRepository.MarkModuleAsComplete(moduleId));
            }
            catch (Exception ex)
            {
                appMonitoringService.ExportError(ex);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Get a list of words of a course.
        /// </summary>
        /// <response code="200">The list of words</response>
        [HttpGet("GetCourseWords")]
        [ProducesResponseType(typeof(List<WordViewModel>), StatusCodes.Status200OK)]
        public ActionResult GetCourseWords([FromQuery] string moduleId)
        {
            try
            {       
                return Ok(wordRepository.GetByModuleId(moduleId));
            }
            catch (Exception ex)
            {
                appMonitoringService.ExportError(ex);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Delete selected course word by courseId and wordId.
        /// </summary>
        /// <response code="200">Success/fail</response>
        [HttpDelete("DeleteCourseWord")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public ActionResult DeleteCourseWord([FromBody] DeleteCourseWordModel model)
        {
            try
            {       
                return Ok(courseRepository.DeleteCourseWord(model.ModuleId, model.WordId, UserId));
            }
            catch (Exception ex)
            {               
                var exceptionData = new Dictionary<string, object>();

                if (model != null)
                {
                    exceptionData["CourseId"] = model.ModuleId;
                    exceptionData["wordId"] = model.WordId;
                }

                appMonitoringService.ExportError(ex, exceptionData);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Delete selected course by id.
        /// </summary>
        /// <response code="200">Success/fail</response>
        [HttpDelete("DeleteCourseById")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public ActionResult DeleteCourseById([FromQuery] string courseId)
        {
            try
            {       
                return Ok(courseRepository.DeleteCourseById(courseId, UserId));
            }
            catch (Exception ex)
            {               
                var exceptionData = new Dictionary<string, object>();
                
                exceptionData["courseId"] = courseId;
                
                appMonitoringService.ExportError(ex, exceptionData);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Set word difficulty for selected word by wordId.
        /// It will create a record against the UserId.
        /// </summary>
        /// <response code="200">Success/fail</response>
        [HttpPut("SetWordDifficulty")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public ActionResult SetWordDifficulty([FromBody] SetWordDifficultyModel model)
        {
            try
            {       
                return Ok(wordDifficultyRepository.SetWordDifficulty(model.DifficultyId, model.WordId, UserId));
            }
            catch (Exception ex)
            {               
                var exceptionData = new Dictionary<string, object>();

                if (model != null)
                {
                    exceptionData["WordId"] = model.WordId;
                    exceptionData["DifficultyId"] = model.DifficultyId;
                }
                
                appMonitoringService.ExportError(ex, exceptionData);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Get a list of words by rating level for specific user
        /// </summary>
        /// <response code="200">Success/fail</response>
        [HttpPost("GetWordsByDifficulty")]
        [ProducesResponseType(typeof(List<WordViewModel>), StatusCodes.Status200OK)]
        public ActionResult GetWordsByDifficulty([FromBody] GetWordsByDifficultyModel model)
        {
            try
            {       
                return Ok(wordDifficultyRepository.GetWordsByDifficulty(model.DifficultyId, model.LanguageId, UserId));
            }
            catch (Exception ex)
            {               
                var exceptionData = new Dictionary<string, object>();
                
                if (model != null)
                {
                    exceptionData["LanguageId"] = model.LanguageId;
                    exceptionData["DifficultyId"] = model.DifficultyId;
                }
                
                appMonitoringService.ExportError(ex, exceptionData);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Get a count of words by rating level for specific user
        /// </summary>
        /// <response code="200">Success/fail</response>
        [HttpPost("GetWordCountByDifficulty")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public ActionResult GetWordCountByDifficulty([FromBody] GetWordsByDifficultyModel model)
        {
            try
            {       
                return Ok(wordDifficultyRepository.GetWordCountByDifficulty(model.DifficultyId, model.LanguageId, UserId));
            }
            catch (Exception ex)
            {               
                var exceptionData = new Dictionary<string, object>();
                
                if (model != null)
                {
                    exceptionData["LanguageId"] = model.LanguageId;
                    exceptionData["DifficultyId"] = model.DifficultyId;
                }
                
                appMonitoringService.ExportError(ex, exceptionData);

                return ErrorStatusCode;
            }
        }
        
        /// <summary>
        /// Pass a wordId to get an audio for the selected word.
        /// </summary>
        /// <param name="wordId">The ID of the selected word</param>
        /// <response code="200">A FileStreamResult that represents an audio file</response>
        [HttpPost("StreamAudio")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        public ActionResult StreamAudio(string wordId)
        {
            try
            {
                var audio = wordRepository.GetFileStreamById(wordId);
                if (audio == null || audio.Length == 0)
                    return NotFound();

                return new FileStreamResult(audio, "audio/mpeg");
            }
            catch (Exception ex)
            {
                var exceptionData = new Dictionary<string, object>();

                exceptionData["wordId"] = wordId;

                appMonitoringService.ExportError(ex, exceptionData);
                
                return ErrorStatusCode;
            }
        }
    }
}
