using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using E_LEARNP.Data;
using E_LEARNP.Models;
using System.Text;
using System.Collections;
namespace E_LEARNP.Controllers
{
    public class stController : Controller
    {
        decimal total = 0.0m;
        decimal average = 0.0m;
        int result;

        StringBuilder sb = new StringBuilder();

        int count2 = 0;
        string z = "";
        string a = "";
        String grade = "";
        string subj = "";
        int p = 0;
        List<string> SubList11 = new List<string>();
        //List<string> SubList2 = new List<string>();
        List<string> SubList33 = new List<string>();

        List<string> listNames = new List<string>();
        //double[] myArray;
        List<string> SubList = new List<string>();
        List<string> SubList2 = new List<string>();
        List<string> SubList3 = new List<string>();
        List<string> SubList9 = new List<string>();
        List<string> lists = new List<string>();
        List<stut> stu = new List<stut>();
        ArrayList lst = new ArrayList();
        List<string>[]? nam;
        ArrayList subjts = new ArrayList();
        ArrayList score = new ArrayList();
        IQueryable<string>? StScore;











        List<string> Lists = new List<string>();
        List<string> Listf = new List<string>();
        List<SUBJ> ListN = new List<SUBJ>();
        List<SUBJ> Listt = new List<SUBJ>();
        int count = 0;

        private readonly ELContext _context;

        public stController(ELContext context)
        {
            _context = context;
        }

        // GET: st
        public async Task<IActionResult> Index()
        {
            return View(await _context.stuts.ToListAsync());
        }

        // GET: st/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stut = await _context.stuts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stut == null)
            {
                return NotFound();
            }

            return View(stut);
        }

        // GET: st/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: st/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Name,Class,Department,Subject,Score,ExamtypeD,Session,Term")] stut stut)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(stut);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(stut);
        //}

        //// GET: st/Edit/5
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var stut = await _context.stuts.FindAsync(id);
        //    if (stut == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(stut);
        //}

        //// POST: st/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to, for 
        //// more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Class,Department,Subject,Score,ExamtypeD,Session,Term")] stut stut)
        //{
        //    if (id != stut.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(stut);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!stutExists(stut.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(stut);
        //}

        //// GET: st/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var stut = await _context.stuts
        //        .FirstOrDefaultAsync(m => m.Id == id);
        //    if (stut == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(stut);
        //}

        //// POST: st/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var stut = await _context.stuts.FindAsync(id);
        //    _context.stuts.Remove(stut);
        //    await _context.SaveChangesAsync();
        //    return RedirectToAction(nameof(Index));
        //}

        //private bool stutExists(int id)
        //{
        //    return _context.stuts.Any(e => e.Id == id);


        //}

        public ActionResult Alpha()
        {


            var person = "SS2";


            //var subt = from gq in  _context.stuts where gq. Class == person select gq.Subject;
            var subt = from gq in _context.stuts select gq.Subject;

            SubList33.AddRange(subt.Distinct());

            var NameQuerys = from gq in _context.stuts where gq.Class == person select gq.Name;
            listNames.AddRange(NameQuerys.Distinct());

            foreach (var st in listNames)
            {

                var subtss = from gq in _context.stuts where gq.Name == st && gq.Class == person select gq.Subject;


                List<string> SubList22 = new List<string>();
                SubList22.AddRange(subtss.Distinct());
                var ms = SubList33.Except(SubList22).ToList();
                //SubList11 = SubList33
                //    .Except(SubList22)
                //    .ToList();

                for (int i = 0; i < ms.Count; i++)
                {
                    var stuts = new List<stut> {
            new stut { Name = st, Subject = ms[i], Score = "0.0", Class = person},


                };
                    stuts.ForEach(s => _context.stuts.Add(s));
                    _context.SaveChanges();

                }

            }

            //int a = 0;
            //int c = 0;
            //int b = 0;

            ///*  string details = " [{ */""Name"":""Carson"",""Subject"":""MATHS"", ""Score"":""100""},{ ""Name"" : ""Carson"", ""Subject"":""PHYSICS"", ""Score"":""90""},{ ""Name"" : ""Carson"",:""Subject"":""CHEMISTRY"", ""Score"":""100""},{ ""Name"" : ""Carson"", ""Subject"":""BIOLOGY"", ""Score"":""95""}]"






            //var names = from s in  _context.stuts

            //        select s;

            var NameQuery = from gq in _context.stuts.Where(s => s.Class == person) select gq.Name;
            SubList.AddRange(NameQuery.Distinct());
            //ViewBag.Grade = new SelectList(SubList);

            var subts = from gq in _context.stuts select gq.Subject;
            SubList2.AddRange(subts.Distinct());
            p = SubList2.Count;
            nam = new List<string>[p];


            for (int i = 0; i < SubList.Count; i++)
            {
                var s1 = SubList[i];

                for (int j = 0; j < SubList2.Count; j++)

                {

                    a = SubList2[j];

                    StScore = from gq in _context.stuts.Where(s => s.Name == s1 && s.Subject == a && s.Class == person) select gq.Score;



                    SubList3.AddRange(StScore);




                }


                var Sname = SubList[i];
                //foreach(var item in SubList3)
                // {
                //     k++;


                //     lst[k] = item[k];



                // }






                show(Sname, a, SubList2, SubList3);




            }
            ViewBag.Names = SubList;
            ViewBag.Subjects = p;
            ViewBag.Scores = SubList9;
            ViewData["recod"] = z;

            return View();

        }

        private void show(string Sname, String a, List<string> subList2, List<string> subList3)
        {

            var sub = "";
            count++;
            count2++;
            var su1 = "POS";
            var n = "stuts";
            var su = "fh";
            if (count == 1)

            {
                sb.Append("<thead>");
                sb.Append("<tr>");


                subj = "sbj";
                sb.Append("<th class=" + su1 + ">" + su1 + "</th>");
                sb.Append("<th class=" + subj + ">" + n + "</th>");

                for (int i = 0; i < subList2.Count; i++)
                {

                    sub = "sub" + i;




                    sb.Append("<th id=" + sub + "class=" + subj + " style=\"color:black; font-weight:bold\" >" + subList2[i] + "</th>");


                }
                sb.Append("<th id=" + sub + "class=" + subj + " style=\"color:black; font-weight:bold\" >" + "Total" + "</th>");
                sb.Append("<th id=" + sub + "class=" + subj + " style=\"color:black; font-weight:bold\" >" + "Average" + "</th>");
                sb.Append("<th id=" + sub + "class=" + subj + " style=\"color:black; font-weight:bold\" >" + "Grade" + "</th>");
                sb.Append("</tr>");
                sb.Append("</thead>");

            }


            sb.Append("<tr>");

            //}

            sb.Append("<td class=" + su + ">" + " " + "</td>");
            sb.Append("<td class=" + Sname + ">" + Sname + "</td>");
            for (int j = 0; j < subList3.Count(); j++)

            {
                sb.Append("<td class=" + Sname + ">" + subList3[j] + "</td>");
                Int32.TryParse(subList3[j], out result);
                if (result != 0)
                {
                    total = total + decimal.Parse(subList3[j]);
                    //var s = Sname + "s" + j;

                }



            }
            average = (total / subList2.Count);
            var avr = $"{average:F2}";

            switch (decimal.Parse(avr))
            {
                case decimal i when i == 0 && i <= 0:
                    grade = "F";
                    break;
                case decimal i when i > 0 && i <= 50:
                    grade = "F";
                    break;
                case decimal i when i > 50 && i < 60:
                    grade = "C";
                    break;

                case decimal i when i >= 60 && i <= 70:
                    grade = "B";
                    break;
                case decimal i when i > 70 && i <= 80:
                    grade = "A3";
                    break;
                case decimal i when i > 80 && i <= 90:
                    grade = "A2";
                    break;
                case decimal i when i > 90 && i <= 100:
                    grade = "A1";
                    break;


            }
            sb.Append("<td class=" + Sname + ">" + total + "</td>");
            sb.Append("<td class=" + Sname + ">" + avr + "</td>");
            sb.Append("<td class=" + Sname + ">" + grade + "</td>");
            //sb.Append("</tbody>");
            sb.Append("</tr>");

            z = sb.ToString();
            total = 0;
            subList3.Clear();
        }

    }
}
