using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Data;

using System.Data.SqlClient;

using VisualSoftechApi.Models;

using VisualSoftechApi.Services;

namespace VisualSoftechApi.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    public class StudentsController : ControllerBase

    {

        private readonly DbHelper _db;

        private readonly IWebHostEnvironment _env;

        public StudentsController(DbHelper db, IWebHostEnvironment env)

        {

            _db = db;

            _env = env;

        }

        // --------------------------------------------------------------

        // 1. GET ALL STUDENTS (INDEX PAGE) WITH PAGINATION

        // --------------------------------------------------------------

        [HttpGet]

        [Authorize]

        public IActionResult GetAll(int page = 1, int pageSize = 10)

        {

            int offset = (page - 1) * pageSize;

            string sql = $@"

                SELECT sm.student_id, sm.name, sm.age, sm.address, sm.phone, sm.photos, sn.state_name

                FROM student_master sm

                JOIN state_name sn ON sm.state_id = sn.state_id

                ORDER BY sm.student_id

                OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY;

            ";

            DataTable dt = _db.ExecuteDataTable(sql);

            int total = Convert.ToInt32(_db.ExecuteScalar("SELECT COUNT(*) FROM student_master"));

            var students = new List<object>();

            foreach (DataRow row in dt.Rows)

            {

                int studentId = Convert.ToInt32(row["student_id"]);

                // Fetch subjects

                DataTable dtSub = _db.ExecuteDataTable(

                    "SELECT subject_name FROM student_detail WHERE student_id=@id",

                    new SqlParameter("@id", studentId)

                );

                var subjects = dtSub.AsEnumerable()

                                    .Select(s => s["subject_name"].ToString())

                                    .ToList();

                students.Add(new

                {

                    student_id = studentId,

                    name = row["name"],

                    age = row["age"],

                    address = row["address"],

                    phone = row["phone"],

                    photos = row["photos"],

                    state_name = row["state_name"],

                    subjects = subjects

                });

            }

            return Ok(new ApiResponse

            {

                Success = true,

                Data = new

                {

                    items = students,

                    total = total

                }

            });

        }

        // --------------------------------------------------------------

        // 2. GET SINGLE STUDENT (EDIT PAGE)

        // --------------------------------------------------------------

        [HttpGet("{id}")]

        [Authorize]

        public IActionResult Get(int id)

        {

            DataTable dt = _db.ExecuteDataTable(

                "SELECT * FROM student_master WHERE student_id=@id",

                new SqlParameter("@id", id)

            );

            if (dt.Rows.Count == 0)

                return NotFound(new ApiResponse { Success = false, Message = "Student not found" });

            var row = dt.Rows[0];

            DataTable dtSub = _db.ExecuteDataTable(

                "SELECT subject_name FROM student_detail WHERE student_id=@id",

                new SqlParameter("@id", id)

            );

            var subjects = dtSub.AsEnumerable()

                                .Select(s => s["subject_name"].ToString())

                                .ToList();

            return Ok(new ApiResponse

            {

                Success = true,

                Data = new

                {

                    student_id = row["student_id"],

                    name = row["name"],

                    age = row["age"],

                    dob = row["dob"],

                    address = row["address"],

                    state_id = row["state_id"],

                    phone = row["phone"],

                    photos = row["photos"],

                    subjects = subjects

                }

            });

        }

        // --------------------------------------------------------------

        // 3. CREATE STUDENT (CREATE PAGE)

        // --------------------------------------------------------------

        [HttpPost]

        [Authorize]

        public IActionResult Create()

        {

            var form = Request.Form;

            string name = form["name"];

            int age = int.Parse(form["age"]);

            DateTime dob = DateTime.Parse(form["dob"]);

            string address = form["address"];

            int stateId = int.Parse(form["state_id"]);

            string phone = form["phone"];

            string subjects = form["subjects"]; // comma separated

            string? photosValue = null;

            // Multiple photo upload

            var files = Request.Form.Files;

            if (files.Count > 0)

            {

                string uploadPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");

                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                List<string> filenames = new();

                foreach (var file in files)

                {

                    string ext = Path.GetExtension(file.FileName);

                    string filename = Guid.NewGuid().ToString() + ext;

                    string path = Path.Combine(uploadPath, filename);

                    using (var stream = new FileStream(path, FileMode.Create))

                    {

                        file.CopyTo(stream);

                    }

                    filenames.Add(filename);

                }

                photosValue = string.Join(";", filenames);

            }

            // Insert student

            string sql = @"

                INSERT INTO student_master (name, age, dob, address, state_id, phone, photos)

                VALUES (@name, @age, @dob, @address, @state_id, @phone, @photos);

                SELECT SCOPE_IDENTITY();

            ";

            int newId = Convert.ToInt32(_db.ExecuteScalar(sql,

                new SqlParameter("@name", name),

                new SqlParameter("@age", age),

                new SqlParameter("@dob", dob),

                new SqlParameter("@address", address),

                new SqlParameter("@state_id", stateId),

                new SqlParameter("@phone", phone),

                new SqlParameter("@photos", (object?)photosValue ?? DBNull.Value)

            ));

            // Insert subjects

            if (!string.IsNullOrEmpty(subjects))

            {

                string[] subs = subjects.Split(',');

                foreach (var s in subs)

                {

                    _db.ExecuteNonQuery(

                        "INSERT INTO student_detail (student_id, subject_name) VALUES (@id, @sub)",

                        new SqlParameter("@id", newId),

                        new SqlParameter("@sub", s.Trim())

                    );

                }

            }

            return Ok(new ApiResponse { Success = true, Message = "Student added successfully" });

        }

        // --------------------------------------------------------------

        // 4. UPDATE STUDENT (EDIT PAGE)

        // --------------------------------------------------------------

        [HttpPut("{id}")]

        [Authorize]

        public IActionResult Update(int id)

        {

            var form = Request.Form;

            // Password check

            string password = form["update_password"];

            if (password != "72991")

            {

                return Unauthorized(new ApiResponse

                {

                    Success = false,

                    Message = "Wrong Password"

                });

            }

            string name = form["name"];

            int age = int.Parse(form["age"]);

            DateTime dob = DateTime.Parse(form["dob"]);

            string address = form["address"];

            int stateId = int.Parse(form["state_id"]);

            string phone = form["phone"];

            string subjects = form["subjects"];

            string? photosValue = null;

            // Handle new uploaded photos

            var files = Request.Form.Files;

            if (files.Count > 0)

            {

                string uploadPath = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");

                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                List<string> filenames = new();

                foreach (var file in files)

                {

                    string filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                    string path = Path.Combine(uploadPath, filename);

                    using (var stream = new FileStream(path, FileMode.Create))

                    {

                        file.CopyTo(stream);

                    }

                    filenames.Add(filename);

                }

                photosValue = string.Join(";", filenames);

            }

            // Update master

            string sql = @"

                UPDATE student_master 

                SET name=@name, age=@age, dob=@dob, address=@address, 

                    state_id=@state_id, phone=@phone, photos=@photos, updated_at=GETDATE()

                WHERE student_id=@id

            ";

            _db.ExecuteNonQuery(sql,

                new SqlParameter("@name", name),

                new SqlParameter("@age", age),

                new SqlParameter("@dob", dob),

                new SqlParameter("@address", address),

                new SqlParameter("@state_id", stateId),

                new SqlParameter("@phone", phone),

                new SqlParameter("@photos", (object?)photosValue ?? DBNull.Value),

                new SqlParameter("@id", id)

            );

            // Update subjects

            _db.ExecuteNonQuery("DELETE FROM student_detail WHERE student_id=@id",

                new SqlParameter("@id", id));

            if (!string.IsNullOrEmpty(subjects))

            {

                foreach (var s in subjects.Split(','))

                {

                    _db.ExecuteNonQuery(

                        "INSERT INTO student_detail (student_id, subject_name) VALUES (@id, @sub)",

                        new SqlParameter("@id", id),

                        new SqlParameter("@sub", s.Trim())

                    );

                }

            }

            return Ok(new ApiResponse

            {

                Success = true,

                Message = "Student updated successfully"

            });

        }

        // --------------------------------------------------------------

        // 5. DELETE STUDENT

        // --------------------------------------------------------------

        [HttpDelete("{id}")]

        [Authorize]

        public IActionResult Delete(int id)

        {

            _db.ExecuteNonQuery("DELETE FROM student_master WHERE student_id=@id",

                new SqlParameter("@id", id));

            return Ok(new ApiResponse { Success = true, Message = "Deleted successfully" });

        }

        // --------------------------------------------------------------

        // 6. GET STATES

        // --------------------------------------------------------------

        [HttpGet("states")]

        [Authorize]

        public IActionResult GetStates()

        {

            DataTable dt = _db.ExecuteDataTable("SELECT * FROM state_name ORDER BY state_name");

            var list = dt.AsEnumerable()

                         .Select(s => new

                         {

                             id = s["state_id"],

                             name = s["state_name"]

                         });

            return Ok(new ApiResponse { Success = true, Data = list });

        }

        // --------------------------------------------------------------

        // 7. ADD STATE

        // --------------------------------------------------------------

        [HttpPost("states")]

        [Authorize]

        public IActionResult AddState([FromBody] dynamic body)

        {

            string stateName = body.name;

            _db.ExecuteNonQuery(

                "INSERT INTO state_name (state_name) VALUES (@name)",

                new SqlParameter("@name", stateName));

            return Ok(new ApiResponse

            {

                Success = true,

            Message = "State added successfully"

            });

        }

    }

}