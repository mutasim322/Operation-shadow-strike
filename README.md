# Operation Shadow Strike

لعبة تصويب بمنظور الشخص الثالث في قاعدة صحراوية، بنظام موجات. Unity 6 (6000.0.58f2) + URP + C#.
كل العالم يُبنى برمجياً من `GameBootstrap` في المشهد `Assets/Scenes/Main.unity`.

## التحكم
عصا يسار للمشي (ادفعها للنهاية للجري)، سحب على النصف الأيمن للكاميرا، أزرار FIRE وJUMP وRELOAD.
في المحرر: WASD وSpace وF للإطلاق وR للتلقيم.

## بناء APK: خطوات الرخصة المطلوبة منك
تحتاج حاسوباً لمرة واحدة:
1. ثبّت Unity Hub وسجّل الدخول.
2. من Preferences ثم Licenses اختر Add ثم Get a free personal license.
3. افتح ملف الرخصة:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
4. في GitHub: Settings ثم Secrets and variables ثم Actions، أضف:
   - `UNITY_LICENSE`: محتوى ملف ulf كاملاً
   - `UNITY_EMAIL`: بريد حساب Unity
   - `UNITY_PASSWORD`: كلمة المرور
5. من تبويب Actions شغّل **Build Android APK**، ثم نزّل `operation-shadow-strike-apk` من Artifacts.

مرجع: https://game.ci/docs/github/activation

## الرفع من الهاتف
1. أنشئ مستودعاً باسم `operation-shadow-strike` مع تفعيل Add a README.
2. Add file ثم Upload files وارفع الملف المضغوط.
3. Code ثم Codespaces ثم Create codespace، ونفّذ:

       unzip -o operation-shadow-strike.zip && rm operation-shadow-strike.zip && git add -A && git commit -m "First version" && git push

إذا رُفض الدفع بسبب صلاحية workflows: نفّذ `git rm --cached -r .github && git commit --amend --no-edit && git push`،
ثم أنشئ `.github/workflows/android.yml` من موقع GitHub والصق محتواه.

## الحالة
لم يُجرَّب تجميع المشروع أو بناؤه بعد. أول تشغيل لـ Actions هو الاختبار الفعلي.
