<h1 align="center">🔍 Revit Project Family Renamer R24</h1>

<p align="center">
  <strong>Revit Add-in สำหรับเปลี่ยนชื่อไฟล์แฟมิลี่ภายในโปรเจกต์ (Loaded Families) ในโมเดล Revit 2024 โดยตรง</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Revit%20API-2024-blue?style=for-the-badge&logo=autodesk" alt="Revit 2024">
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp" alt="C#">
  <img src="https://img.shields.io/badge/UI-WPF-512BD4?style=for-the-badge" alt="WPF">
  <img src="https://img.shields.io/badge/Framework-.NET%208-512BD4?style=for-the-badge" alt=".NET 8">
</p>

---

## 💡 ภาพรวม (Overview)
เครื่องมือ **Revit Project Family Renamer R24** จะช่วยจัดการและตั้งชื่อแฟมิลี่ใหม่ (Find and Replace) ในส่วนของ Loaded Families ภายในโปรเจกต์ Revit อย่างมีประสิทธิภาพ ไม่ต้องเสียเวลามานั่งไล่เปลี่ยนชื่อทีละตัวจากใน Project Browser อีกต่อไป

## ✨ ฟีเจอร์หลัก (Key Features)
- 🚀 **Find and Replace แบบ Bulk:** เปลี่ยนชื่อแฟมิลี่หลายๆ ตัวพร้อมกันได้ในคลิกเดียวผ่านหน้าต่างโมเดล
- 🎯 **Advanced Filtering:** ค้นหาชื่อแฟมิลี่ที่ต้องการแก้ไขได้อย่างรวดเร็ว
- 🔄 **Safe Execution:** ควบคุมการทำงานผ่าน Transaction ใน Revit API ให้การแก้ไขชื่อโมเดลเป็นไปอย่างปลอดภัย
- 🎨 **UI ทันสมัย:** ดีไซน์หน้าต่าง WPF ช่วยให้ผู้ใช้งานเลือกเช็คกล่องและกรอกข้อมูลการค้นหาได้อย่างง่ายดาย

## 🛠️ การติดตั้ง (Installation)
1. Build โปรเจกต์ด้วย Visual Studio (ใช้ Target Framework `.NET 8`) หรือนำโฟลเดอร์ Release ไปใช้
2. คัดลอกโฟลเดอร์ `bin` ไปไว้ในพื้นที่เก็บเครื่องมือ (Tools) ของคุณ
3. นำไฟล์ `RevitProjectFamilyRenamer_R24.addin` ไปแก้ไขตัว `<Assembly>` ให้ชี้ตำแหน่งไปยังไฟล์ `.dll` ของโปรเจกต์ให้ถูกต้อง
4. นำไฟล์ `.addin` นี้ไปวางไว้ที่ `%APPDATA%\Autodesk\Revit\Addins\2024`
5. ปิดและเปิดโปรแกรม Autodesk Revit 2024 ใหม่อีกครั้ง

## 🚀 วิธีใช้งาน (How to Use)
1. เปิดโมเดล Revit 2024
2. ไปที่แท็บ Ribbon หรือรันคำสั่งจาก External Tools
3. หน้าต่าง **Family Renamer** จะเด้งขึ้นมา
4. ระบุคำที่ต้องการค้นหา (Find) และคำที่ต้องการเปลี่ยน (Replace) ระบบจะแสดงรายชื่อแฟมิลี่ทั้งหมดที่ตรงกัน
5. เลือกแฟมิลี่ที่ต้องการ และกด **Execute** เพื่อทำการเปลี่ยนชื่อในโปรเจกต์

## 🧑💻 ประวัติการพัฒนา (Development Log)
โปรเจกต์นี้มีไฟล์บันทึกการอัปเดต (`CHANGELOG.md`) (ใช้เป็นการภายใน) เพื่อใช้ติดตามฟีเจอร์และอัปเดตต่างๆ

---
*พัฒนาด้วย ❤️ เพื่อยกระดับการทำงานสาย BIM*
