using Amazon.Lambda.AspNetCoreServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentApi.Data;
using StudentApi.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentApi
{
    // Classe para execução local com dotnet run
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    webBuilder.UseUrls("http://0.0.0.0:3000");
                });
    }

    // Entry point para AWS Lambda
    public class LambdaEntryPoint : APIGatewayProxyFunction
    {
        protected override void Init(IWebHostBuilder builder)
        {
            builder.UseStartup<Startup>();
        }
    }

    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "Student API", Version = "v1" });
            });

            services.AddDbContext<DatabaseContext>();
            
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, DatabaseContext context)
        {
            // Garantir que o banco existe e está migrado
            context.Database.EnsureCreated();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API v1"));
            }

            app.UseCors();
            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public StudentsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await _context.Students
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null || !student.IsActive)
            {
                return NotFound(new { message = "Estudante não encontrado" });
            }

            return student;
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(CreateStudentDto dto)
        {
            // Verificar se email já existe
            if (await _context.Students.AnyAsync(s => s.Email == dto.Email))
            {
                return BadRequest(new { message = "Email já cadastrado" });
            }

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Course = dto.Course,
                Age = dto.Age,
                CreatedAt = DateTime.UtcNow
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            
            if (student == null || !student.IsActive)
            {
                return NotFound(new { message = "Estudante não encontrado" });
            }

            // Atualizar apenas campos fornecidos
            if (!string.IsNullOrEmpty(dto.Name))
                student.Name = dto.Name;
            
            if (!string.IsNullOrEmpty(dto.Email))
            {
                // Verificar se novo email já existe
                if (await _context.Students.AnyAsync(s => s.Email == dto.Email && s.Id != id))
                {
                    return BadRequest(new { message = "Email já cadastrado" });
                }
                student.Email = dto.Email;
            }
            
            if (!string.IsNullOrEmpty(dto.Course))
                student.Course = dto.Course;
            
            if (dto.Age.HasValue)
                student.Age = dto.Age.Value;
            
            student.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(student);
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            
            if (student == null)
            {
                return NotFound(new { message = "Estudante não encontrado" });
            }

            // Soft delete
            student.IsActive = false;
            student.UpdatedAt = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return Ok(new { message = "Estudante removido com sucesso" });
        }

        // GET: api/students/stats
        [HttpGet("stats")]
        public async Task<ActionResult> GetStats()
        {
            var stats = await _context.Students
                .Where(s => s.IsActive)
                .GroupBy(s => s.Course)
                .Select(g => new 
                {
                    Course = g.Key,
                    Count = g.Count(),
                    AverageAge = g.Average(s => s.Age)
                })
                .ToListAsync();

            var total = await _context.Students.CountAsync(s => s.IsActive);

            return Ok(new 
            {
                TotalStudents = total,
                ByCourse = stats,
                GeneratedAt = DateTime.UtcNow
            });
        }
    }

    // Health Check Controller
    [ApiController]
    [Route("")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetHealth()
        {
            return Ok(new 
            {
                Status = "Healthy",
                Service = "Student API Lambda",
                Version = "1.0.0",
                Timestamp = DateTime.UtcNow
            });
        }
    }
}