using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using cSharp2022.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;
using cSharp2022.Extensions;
using cSharp2022.Helpers;
using Microsoft.AspNetCore.Hosting;

namespace cSharp2022
{
    public class HomeController : Controller
    {
        private readonly MuhContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeController(MuhContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet("/")]
        public ViewResult Land()
        {
            return View("Landing");
        }

        [HttpGet("/tracks")]
        public ViewResult Dash()
        {
            try
            {
                List<Recordis> Records = _context.Recs
                    .Include(c => c.Comments)
                    .Include(v => v.Aversions)
                    .Include(g => g.Gears)
                    .ThenInclude(con => con.Gear)
                    .ToList();
                
                return View("Dashboard", Records);
            }
            catch (MySqlConnector.MySqlException ex)
            {
                Console.WriteLine($"DB failed: {ex}");
                return View("Dashboard", new List<Recordis>());
            }
        }
        
        [HttpGet("/track/comments/{recId:int}")]
        public JsonResult RetrieveComments(int recId)
        {
            // Retrieve the entry with its comments, if it exists
            var entry = _context.Recs
                .Include(c => c.Comments)
                .FirstOrDefault(t => t.RecordisId == recId);
            
            if (entry == null)
                return Json(new List<Comment>()); // Return an empty list if no track found
            
            // Retrieve comments for the track
            var coms = entry.Comments ?? new List<Comment>();

            // Store the comments in session if not already set
            if (HttpContext.Session.GetObjectFromJson<List<Comment>>("Thoughts") == null)
                HttpContext.Session.SetObjectAsJson("Thoughts", coms);
            
            // Return comments as JSON
            return Json(coms);
        }
        
        [HttpGet("track/{recId}")]
        public IActionResult RecordDetails(int recId)
        {
            var selectedTrack = _context.Recs
                .Include(r => r.Gears)
                .ThenInclude(g => g.Gear)
                .Include(r => r.Comments)
                .Include(r => r.Aversions)
                .FirstOrDefault(r => r.RecordisId == recId);

            if (selectedTrack == null) return NotFound();
            

            return View("RecordDetails", selectedTrack);
        }
 

        [HttpGet("new-track")]
        public IActionResult DisplayNewRecForm()
        {
            return View("NewRecordForm");
        }

        [HttpGet("/edit/track/add-version/{recId:int}")]
        public IActionResult DisplayAddVersionForm(int recId)
        {
            System.Console.WriteLine("ADDING a VERSION");
            ViewBag.RecordisId = recId;
            return View("AddVForm");
        }

        // [HttpPost("/edit/track/post-version/{recId:int}")]
        
        [HttpPost]
        public async Task<IActionResult> SubmitAversion(Aversion fromForm, IFormFile uploadFile, int recId)
        {
            var folderName = _context.Recs.SingleOrDefault(t => t.RecordisId == recId);
            if (uploadFile != null && uploadFile.Length > 0)
            {
                var fileName = Path.GetFileName(uploadFile.FileName);
                var trackNameDir = $"wwwroot/audio/{@folderName.Title}";
                if (!Directory.Exists(trackNameDir))
                {
                    Directory.CreateDirectory(trackNameDir);
                }

                if (fileName != null)
                {
                    var filePath =
                        Path.Combine(Directory.GetCurrentDirectory(), trackNameDir,
                            fileName); //get a path of file for playback

                    await using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadFile.CopyToAsync(fileStream);
                    }

                    string[] suffixes = { "Bytes", "KB", "MB", "GB", "TB", "PB" };

                    string FormatSize(Int64 bytes)
                    {
                        int counter = 0;
                        decimal number = (decimal)bytes;
                        while (Math.Round(number / 1024) >= 1)
                        {
                            number /= 1024;
                            counter++;
                        }

                        return $"{number:n1}{suffixes[counter]}"; //do not use String.format
                    }

                    string size = FormatSize(uploadFile.Length);
                    fromForm.Length = size;
                    fromForm.MediaFilePath = filePath;
                }

                fromForm.RecordisId = recId;
                fromForm.Title = fileName;
                _context.Add(fromForm);
                await _context.SaveChangesAsync();
                return RedirectToAction("RecordDetails", new { recId });
            }

            return View("Dashboard");
        }

        // ########################  VERSION   ###################
        [HttpGet("version/delete/{trackId}/{vId}/")]
        public IActionResult DeleteVersion(int trackId, int vId)
        {
            var target = _context.Aversions
                .FirstOrDefault(
                    t => t.AversionId == vId);
            if (target != null) _context.Remove((object)target);
            _context.SaveChanges();
            return RedirectToAction("RecordDetails", new { recId = trackId });
        }

        [HttpPost("/associate2/{trackId:int}/")]
        public IActionResult ConnectTool(Connect fromForm, int trackId)
        {
            var gearExists = _context.Gears.Any(g => g.GearId == fromForm.GearId);

            if (!gearExists)
            {
                return BadRequest("Invalid GearId selected.");
            }

            var alreadyExists = _context.Connects
                .Any(x => x.RecordisId == trackId && x.GearId == fromForm.GearId);

            if (alreadyExists)
            {
                return RedirectToAction("RecordDetails", new { recId = trackId });
            }

            fromForm.RecordisId = trackId;

            _context.Connects.Add(fromForm);
            _context.SaveChanges();

            return RedirectToAction("RecordDetails", new { recId = trackId });
        }

        [HttpGet("delete/{trackId}/{connectId}")] //deletes tool assignments
        public IActionResult DeleteConnect(int connectId, int trackId)
        {
            var x = _context.Connects.FirstOrDefault(c => c.ConnectId == connectId);
            _context.Remove(x);
            _context.SaveChanges();

            return RedirectToAction("RecordDetails", new { recId = trackId });
        }

        [HttpGet("/delete/track/{trackId}")]
        public async Task<IActionResult> DeleteTrack(int trackId)
        {
            System.Console.WriteLine("deleting track "+trackId);
            // Retrieve the track and its related aversions
            var track = await _context.Recs
                .Include(t => t.Aversions)
                .FirstOrDefaultAsync(t => t.RecordisId == trackId);

            if (track == null)
            {
                return NotFound($"Track with ID {trackId} not found.");
            }

            // Remove all related Aversions
            foreach (var aversion in track.Aversions.ToList())
            {
                _context.Aversions.Remove(aversion);
            }

            // Remove the track
            _context.Recs.Remove(track);

            try
            {
                // Save changes asynchronously
                await _context.SaveChangesAsync();

                // Delete the media file if it exists
                if (System.IO.File.Exists(track.MediaFilePath))
                {
                    System.IO.File.Delete(track.MediaFilePath);
                }

                // Get the parent directory path
                var dirPath = Path.GetDirectoryName(track.MediaFilePath);
                if (dirPath != null && Directory.Exists(dirPath))
                {
                    Directory.Delete(dirPath, true); // true to delete recursively
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error during deletion: {e.Message}");
                return StatusCode(500, "An error occurred while deleting the track.");
            }

            return RedirectToAction("Dash");
        }


        [HttpGet("track/play/{trackId}")]
        public IActionResult EntryOpen(string trackName, int trackId)
        {
            var target = _context.Recs.FirstOrDefault(s => s.RecordisId == trackId);
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = @target.MediaFilePath,
                UseShellExecute = true
            };
            Process.Start(psi);
            return RedirectToAction("RecordDetails", new { recId = trackId });
        }
        
        [HttpGet("/comment/track/{recId}")]
        public IActionResult DisplayNewCommentForm(int recId)
        {
            System.Console.WriteLine("Displaying new comment form "+recId);
        
            return View("_CommentForm", new Comment
            {
                RecordisId = recId
            });
        }

        
        // [HttpPost]
        // public IActionResult PostComment(int id, Comment fromForm)
        // {
        //     fromForm.RecordisId = id;
        //
        //     _context.Add(fromForm);
        //     _context.SaveChanges();
        //
        //     return RedirectToAction("RecordDetails", new { recId = id });
        // }
        
        [HttpPost]
        public IActionResult PostComment(Comment fromForm)
        {
            _context.Add(fromForm);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                commentId = fromForm.CommentId,
                title = fromForm.Title,
                content = fromForm.Content,
                createdAt = fromForm.CreatedAt,
                recordisId = fromForm.RecordisId
            });
        }
        
        [HttpPost("add-track")]
        [RequestSizeLimit(100_000_000)] //upload limit 100mb
        public async Task<IActionResult>
            SubmitTrack(Recordis fromForm, IFormFile uploadFile) //we create new entry in table based on the model 
        {
            if (uploadFile != null && uploadFile.Length > 0)
            {
                var fileName = Path.GetFileName(uploadFile.FileName);
                fromForm.Title ??= fileName;
                var folderName = fromForm.Title;
            
                var webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                var trackNameDir = Path.Combine(webRoot, "audio", folderName);

                var filePath = Path.Combine(trackNameDir, fileName);
                // ###################################################
                fromForm.MediaFilePath = filePath;
                fromForm.FileName = uploadFile.FileName;
                fromForm.Artist ??= "Some dude";
                fromForm.Desc ??= "bluh bluh bluh";
                
                if (!Directory.Exists(trackNameDir))
                {
                    Directory.CreateDirectory(trackNameDir);
                }
                
                fromForm.Length = FileSizeFormatter.Format(uploadFile.Length);

                await using (var fileStream = new FileStream(filePath, FileMode.Create))

                {
                    await uploadFile.CopyToAsync(fileStream);
                }

                _context.Recs.Add(fromForm);
                await _context.SaveChangesAsync();
                return RedirectToAction("Dash");
            }

            return NotFound("Did not post");
        }

        // [HttpPost("add-track")]
        // [RequestSizeLimit(100_000_000)]
        // public async Task<IActionResult> SubmitTrack(Recordis FromForm, IFormFile uploadFile)
        // {
        //     if (uploadFile != null && uploadFile.Length > 0)
        //     {
        //         var fileName = Path.GetFileName(uploadFile.FileName);
        //
        //         FromForm.title ??= fileName;
        //
        //         var folderName = FromForm.title;
        //
        //         // CHANGED: remove wwwroot dependency
        //         var trackNameDir = Path.Combine(_env.ContentRootPath, "MediaUploads", folderName);
        //
        //         var filePath = Path.Combine(trackNameDir, fileName);
        //
        //         // IMPORTANT: ensure folder exists BEFORE writing file
        //         if (!Directory.Exists(trackNameDir))
        //         {
        //             Directory.CreateDirectory(trackNameDir);
        //         }
        //
        //         FromForm.fileName = fileName;
        //
        //         FromForm.artist ??= "Dude";
        //         FromForm.desc ??= "bluh bluh bluh";
        //
        //         // FIX: store RELATIVE reference (NOT full physical path)
        //         FromForm.MediaFilePath = Path.Combine(folderName, fileName);
        //
        //         string[] suffixes = { "Bytes", "KB", "MB", "GB", "TB", "PB" };
        //
        //         string FormatSize(long bytes)
        //         {
        //             int counter = 0;
        //             decimal number = bytes;
        //
        //             while (Math.Round(number / 1024) >= 1)
        //             {
        //                 number /= 1024;
        //                 counter++;
        //             }
        //
        //             return $"{number:n1}{suffixes[counter]}";
        //         }
        //
        //         FromForm.length = FormatSize(uploadFile.Length);
        //
        //         using (var fileStream = new FileStream(filePath, FileMode.Create))
        //         {
        //             await uploadFile.CopyToAsync(fileStream);
        //         }
        //
        //         _context.Recs.Add(FromForm);
        //         await _context.SaveChangesAsync();
        //
        //         return RedirectToAction("Dash");
        //     }
        //
        //     return NotFound("Did not post");
        // }

        [HttpGet("/dummy/")]
        public IActionResult Dummy()
        {
            return View("dummy");
        }

        [HttpGet("/edit/track/{recId}/")]
        public IActionResult DisplayEditTrackForm(int recId)
        {
            if (!_context.Recs.Any(d => d.RecordisId == recId))
            {
                return RedirectToAction("Dash");
            }

            FormWrapper theRec = new FormWrapper
            {
                RecForm = _context.Recs.FirstOrDefault(i => i.RecordisId == recId)
            };

            ViewBag.AllGear = _context.Gears.ToList();
            ViewBag.theSong = _context.Recs.FirstOrDefault(p => p.RecordisId == recId);
            ViewBag.UsedConnects = _context.Connects;
            return View("RecordEdit", theRec);
        }

        [HttpPost("update/rec/{id:int}")]
        public IActionResult UpdateRec(int id, Recordis fromForm)
        {
            if (ModelState.IsValid)
            {
                var x = _context.Recs.Where(t => t.RecordisId == id).AsNoTracking().FirstOrDefault();
                fromForm.RecordisId = id;
                string fileName = fromForm.FileName;
                string[] cut = fromForm.MediaFilePath.Split("audio");
                string[] f = cut[1].Split(@fileName);
                string fN = fromForm.Title;
                fromForm.CreatedAt = x.CreatedAt; //for now
                // string updatedPath = FromForm.MediaFilePath.Replace(f[0], "/" + fN + "/"); //update path for playback
                // FromForm.MediaFilePath = updatedPath;
                System.Console.WriteLine(_context.Entry(fromForm).Property("CreatedAt").IsModified); //already false
                _context.Update(fromForm);
                _context.SaveChanges();
                // var path = $"wwwroot\\audio{f[0]}";
                // if (x.title != FromForm.title)
                // {
                //     Directory.Move(@Url.Content($"wwwroot//audio{f[0]}"), @Url.Content($"wwwroot\\audio\\{FromForm.title}"));
                // }
                return RedirectToAction("RecordDetails", new { recId = id });
            }
            else
            {
                return RedirectToAction("RecordEdit");
            }
        }
        // OLD delete comment

        // [HttpGet("/tool/delete/{recordID:int}/{comId:int}/")]
        // public IActionResult DeleteComment(int comId, int recordId)
        // {
        //     var x = _context.Comments.First(t => t.CommentId == comId);
        //     _context.Remove(x);
        //     _context.SaveChanges();
        //
        //     return RedirectToAction("RecordDetails", new { recId = recordId });
        // }
        [HttpPost]
        public IActionResult DeleteComment(int comId)
        {
            var comment = _context.Comments
                .FirstOrDefault(c => c.CommentId == comId);

            if (comment == null)
            {
                return Json(new { success = false });
            }

            _context.Comments.Remove(comment);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                commentId = comId
            });
        }
        
        //experimental
        [HttpGet("convert/{fileName}")]
        public async Task<IActionResult> MciConvertWavMP3(string fileName, bool waitFlag)
        {
            string pworkingDir = "wwwroot/lamecli/";
            string wavFilePath = Path.Combine(pworkingDir, fileName);
            string mp3FilePath = Path.Combine(pworkingDir, fileName.Replace(".wav", ".mp3"));

            // Check if the WAV file exists
            if (!System.IO.File.Exists(wavFilePath))
            {
                return NotFound($"The file {fileName} does not exist.");
            }

            // Prepare the arguments for the conversion
            string outfile = $"-b 32 --resample 22.05 -m m \"{wavFilePath}\" \"{mp3FilePath}\"";
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = Path.Combine(pworkingDir, "lame.exe"),
                Arguments = outfile,
                WindowStyle = System.Diagnostics.ProcessWindowStyle.Minimized,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };

            try
            {
                // Start the conversion process
                using (var process = new System.Diagnostics.Process { StartInfo = psi })
                {
                    process.Start();

                    if (waitFlag)
                    {
                        // Wait for the process to exit asynchronously
                        await Task.Run(() => process.WaitForExit());
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error (consider using a logging framework)
                Console.WriteLine($"Error during conversion: {ex.Message}");
                return StatusCode(500, "An error occurred during the conversion process.");
            }

            return Ok($"Conversion successful. Output file: {mp3FilePath}");
        }
    }
}