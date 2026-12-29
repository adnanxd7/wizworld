def sub(f,*r):
    s=open(f,encoding='utf8',newline='').read()
    for a,b in r: assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w',encoding='utf8',newline='').write(s)
sub('new/Level.cs',
 ("        /// <summary>How many points to draw:",'''        // the player's own choice: 0 automatic, 1 low, 2 medium, 3 high, 4 ultra
        static readonly string[] Names = { "Automatic", "Low", "Medium", "High", "Ultra" }; static readonly string[] Words = { "auto", "low", "medium", "high", "ultra" }; int choice = -1;
        /// <summary>How strong a graphics card the browser names, for instance "nvidia ampere". It tells the maker and the family only.</summary>
        static int Strength(string family)
        {
            var n = family.ToLowerInvariant(); bool Has(string p) => System.Text.RegularExpressions.Regex.IsMatch(n, p);
            if (Has("nvidia")) return Has("lovelace|blackwell|ampere|turing") ? 2 : 1; if (Has("apple")) return 2; if (Has("amd")) return Has("rdna-?[234]") ? 2 : 1; return Has("intel.*(xe-2|hpg)") ? 1 : Has("intel|qualcomm|arm|img") ? 0 : 1;
        }
        static string Asked(string k) { var m = System.Text.RegularExpressions.Regex.Match(Application.absoluteURL ?? "", "[?#&]" + k + "=([^&#]*)"); return m.Success ? Uri.UnescapeDataString(m.Groups[1].Value) : ""; }
        void Set(int c)
        {
            choice = c; var web = Application.platform == RuntimePlatform.WebGLPlayer; var family = web ? Asked("gpu") : ""; var k = c > 0 ? c - 1 : web ? Strength(family) : Strength(SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
            budget = c == 4 ? 8.3e6f : Budget(k); screenH = 0; tried = 0; settled = 0; watch = -3; if (rp) { lighter = false; rp.shadowDistance = oldFar; rp.shadowCascadeCount = oldCascades; rp.mainLightShadowmapResolution = oldMain; rp.additionalLightsShadowmapResolution = oldMore; if (k <= 1) Lighter(); if (k == 0) { rp.shadowDistance = 22; rp.mainLightShadowmapResolution = 1024; rp.additionalLightsShadowmapResolution = 1024; } }
            Debug.Log("Graphics: " + Names[c] + ", " + (web ? family : SystemInfo.graphicsDeviceName) + ", " + SystemInfo.graphicsMemorySize + " MB, strength " + k + ", window " + Screen.width + " x " + Screen.height);
        }
        /// <summary>The next graphics setting, remembered for the next time.</summary>
        void Next() { Set((choice + 1) % Names.Length); PlayerPrefs.SetInt("picture", choice); PlayerPrefs.Save(); Debug.Log("Picture: " + Words[choice]); if (hints) hints.Note("Graphics: " + Names[choice] + (choice == 0 ? ", fits itself to this computer" : ""), 2.5f); }
        /// <summary>How many points to draw:'''),
 ("if (budget <= 0) { var web = Application.platform == RuntimePlatform.WebGLPlayer; var k = web ? 1 : Strength(SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize); budget = Budget(k); if (k == 0 || web) Lighter();      /* a browser does not say which chip it is, so it starts light */ Debug.Log(\"Graphics: \" + SystemInfo.graphicsDeviceName + \", \" + SystemInfo.graphicsMemorySize + \" MB, strength \" + k); }",
  "if (choice < 0) { var q = Array.IndexOf(Words, Asked(\"q\")); var fixedSize = budget; Set(q >= 0 ? q : Mathf.Clamp(PlayerPrefs.GetInt(\"picture\", 0), 0, 4)); if (fixedSize > 0) budget = fixedSize; } if (Controls.Graphics) Next();"),
 ("            Watch(); if (Screen.height == screenH) return;","            if (choice == 0) Watch(); if (Screen.height == screenH) return;"))
s=open('new/Level.cs',encoding='utf8',newline='').read(); i=s.index('Debug.Log("Prepared "'); j=s.index('" s");',i)+6; s=s[:j]+"\n            if (web) for (var e = Time.realtimeSinceStartup + 1.9f; Time.realtimeSinceStartup < e;) yield return null;      // the start page fades out first, so that nothing begins behind it"+s[j:]; open('new/Level.cs','w',encoding='utf8',newline='').write(s)
sub('new/FlightBuild.cs',('"_AScale", .22f, "_Sat", .15f, "_ATint", C(2.2f, 2.3f, 2.45f), "_Metal", .62f, "_Rough", .48f, "_Emit", C(.10f, .112f, .13f), "_EdgeTint", C(.95f, .97f, 1f)','"_AScale", .05f, "_ANormal", 0f, "_Var", 0f, "_Sat", 0f, "_ATint", C(2.3f, 2.36f, 2.46f), "_Metal", .85f, "_Rough", .42f, "_Emit", C(.07f, .076f, .086f), "_EdgeTint", C(1f, 1f, 1f)'))
f='web/page/index.html'; s=open(f,encoding='utf8',newline='').read()
a=s.index("const tell=()=>{"); b=s.index("\nlet steps={}",a); s=s[:a]+"const tell=()=>{const h=location.hash.slice(1).split('&').filter(x=>x&&!/^(q|gpu)=/.test(x));const t=/quality=(\\w+)/.exec(location.hash);h.push('q='+(t?t[1]:quality.value),'gpu='+encodeURIComponent(gpu));history.replaceState(null,'','#'+h.join('&'))};"+s[b:]
assert s.count('devicePixelRatio:1,')==1; s=s.replace('devicePixelRatio:1,','devicePixelRatio:Math.min(window.devicePixelRatio||1,2),'); open(f,'w',encoding='utf8',newline='').write(s)
