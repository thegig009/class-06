using System;
using System.Collections.Generic;
using System.Text;

public class personName
{
	// ===== field =====
	private string _fullname, _title, _fname, _lname;

	// ===== property =====
	public string fullName
	{
		get { return _fullname; }
		set { _fullname = value; }
	}

	public string title
	{
		get { return _title; }
	}

	public string firstName
	{
		get { return _fname; }
	}

	public string lastName
	{
		get { return _lname; }
	}

	// ===== Constructor =====

	// Constructor แบบที่ 1 : รับชื่อเต็ม
	public personName(string fullname)
	{
		_fullname = fullname;
		splitName(fullname);
	}

	// Constructor แบบที่ 2 : ไม่รับค่า
	public personName()
	{
		_fullname = "";
		_title = "";
		_fname = "";
		_lname = "";
	}

	// ===== Method =====

	// Method สำหรับแยกชื่อ (Overload 1)
	private void splitName()
	{
		splitName(_fullname);
	}

	// Method สำหรับแยกชื่อ (Overload 2)
	private void splitName(string fullname)
	{
		if (string.IsNullOrWhiteSpace(fullname))
			return;

		string[] parts = fullname.Trim().Split(' ');
		int index = 0;

		_title = "";

		// คำนำหน้าปกติ
		string[] normalTitle =
		{
			"นาย","นาง","นางสาว","เด็กชาย","เด็กหญิง"
		};

		// ตรวจคำนำหน้า (ปกติ หรือ ลงท้าย .)
		if (normalTitle.Contains(parts[0]) || parts[0].EndsWith("."))
		{
			_title = parts[0];
			index = 1;
		}

		// ชื่อ
		if (parts.Length > index)
			_fname = parts[index];

		// สกุล (รองรับหลายคำ)
		if (parts.Length > index + 1)
			_lname = string.Join(" ", parts.Skip(index + 1));
		else
			_lname = "";
	}
}
