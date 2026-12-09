using System;
using System.Collections.Generic;
using System.IO;

using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;
using Matrix4x4 = UnityEngine.Matrix4x4;
using Debug = UnityEngine.Debug;
using System.Globalization;

namespace Chisel.Import.Source.VPKTools
{
	public class VMT
	{
		public string		MaterialTypeName;

		public RGBColor		Color;
		/// <summary>$color2 - every Source shader's second tint, which the material system multiplies into
		/// $color (BaseShader.h: GetColorParameter "return tint color (color*color2)").</summary>
		public RGBColor		Color2;
		/// <summary>$alpha - the material-wide opacity modulation. Source multiplies this with the
		/// base texture and vertex alpha; it is independent of whether $translucent enables blending.</summary>
		public float?		Alpha;
		/// <summary>$vertexcolor / $vertexalpha - modulate by the mesh's vertex colour and alpha, in the
		/// shaders that honour them (MaterialImporter.VertexColorOf).</summary>
		public bool?		VertexColor;
		public bool?		VertexAlpha;

		public int?			BaseTextureFrame;
		public string       BaseTextureName;
		public string       BaseTexture2Name;
		/// <summary>TextureScroll proxies on $basetexturetransform and $texture2transform: a texture
		/// offset per second, in Source's texture space (t runs down the image).</summary>
		public Vector2?     BaseTextureScroll;
		public Vector2?     Texture2Scroll;
		/// <summary>A TextureScroll proxy on $bumptransform, which replaces that transform by the offset (as above)</summary>
		public Vector2?     BumpTextureScroll;
		public float?       BaseAlphaEnvMapMask;

		public bool?		BumpSelfShadowing;
		public string       BumpMapName;
		public string       BumpMap2Name;
		public string       BumpMap3Name;
		public int?			BumpFrame;
		/// <summary>An AnimatedTexture proxy on $normalmap: frames a second (the water shader's normal map)</summary>
		public float?		NormalMapFrameRate;
		
		public string       NormalMapName;
		public bool?        NormalMapAlphaEnvMapMask;
		public RGBColor     RefractTint;
		public RGBColor     ReflectTint;
		public RGBColor     FogColor;
		public float?       RefractAmount;
		public float?       ReflectAmount;
		/// <summary>Water: the fog under its surface ($fogstart and $fogend in units, $fogenable)</summary>
		public float?       FogStart;
		public float?       FogEnd;
		public bool?        FogEnable;
		/// <summary>Water refracts when it names a $refracttexture, and reflects when it names a $reflecttexture</summary>
		public string       RefractTextureName;
		public string       ReflectTextureName;
		public bool?        ForceCheap;
		public bool?        ForceExpensive;
		/// <summary>Water's cheap version: its $envmap, faded in between these distances (units), by a Fresnel term unless
		/// $nofresnel, which uses $reflectblendfactor instead</summary>
		public float?       CheapWaterStartDistance;
		public float?       CheapWaterEndDistance;
		public bool?        NoFresnel;
		public float?       ReflectBlendFactor;
		/// <summary>Water's $scroll1/$scroll2: with $scroll1, two more normal map lookups scroll by these (texture space per
		/// second)</summary>
		public Vector3?     Scroll1;
		public Vector3?     Scroll2;

		public bool?		SelfIllumination;
		public string       SelfIlluminationMask;
		public string       SelfIlluminationTexture;
		public RGBColor		SelfIlluminationColor;
		public float?       SelfIlluminationAlphaEnvMapMask;

		// EyeRefract. An eye material has no $basetexture: $iris carries the iris, pupil and sclera.
		public string		IrisTextureName;
		public string		CorneaTextureName;
		public string		AmbientOcclusionTextureName;
		public RGBColor		AmbientOcclusionColor;
		public float?		EyeballRadius;
		public float?		Dilation;
		/// <summary>$glossiness: EyeRefract scales the cornea's cubemap reflection by it.</summary>
		public float?		Glossiness;
		public float?		CorneaBumpStrength;
		public float?		ParallaxStrength;

		public bool?		Phong;
		public string       PhongWarpTextureName;
		public string		PhongExponentTextureName;	
		public float?		PhongExponentValue;
		/// <summary>$phongexponentfactor - scales the exponent texture's red channel instead of the
		/// fixed 149, so the exponent becomes 1 + factor * red.</summary>
		public float?		PhongExponentFactor;
		public float?		PhongBoost;
		/// <summary>$phongfresnelranges [facing middle grazing] - Source shapes the phong term with
		/// this.</summary>
		public Vector3?		PhongFresnelRanges;
		/// <summary>$basemapalphaphongmask - take the phong mask from the base texture's alpha
		/// instead of the normal map's.</summary>
		public bool?		BaseMapAlphaPhongMask;
		/// <summary>$lightwarptexture - a ramp the diffuse lighting is looked up in. Not imported, but a
		/// $phong material that has one is drawn by the skin shader even without a normal map
		/// (<see cref="Chisel.Import.Source.VPKTools.MaterialImporter.DrawsPhong"/>).</summary>
		public string		LightWarpTextureName;
		/// <summary>$rimlight - the skin shader's rim light, so it only exists where the material draws phong
		/// (<see cref="Chisel.Import.Source.VPKTools.MaterialImporter.DrawsRimLight"/>).</summary>
		public bool?		RimLight;
		/// <summary>$rimlightexponent (4 when absent) - the exponent of the rim's lobe per light.</summary>
		public float?		RimLightExponent;
		/// <summary>$rimlightboost (1 when absent) - the strength of the ambient light seen along the view ray.</summary>
		public float?		RimLightBoost;
		/// <summary>$rimmask - mask the rim light by the $phongexponenttexture's alpha.</summary>
		public bool?		RimMask;
		public RGBColor		PhongTint;
		public bool?		PhongAlbedoTint;
		
		public string		DetailTextureName;
		public Vector2?		DetailScale;
		public float?		DetailBlendFactor;

		public enum DetailBlendModeType
		{
			Original								= 0,	// 0 = original mode
			AdditiveBase							= 1,	// 1 = ADDITIVE base.rgb+detail.rgb*fblend
			AlphaBlendOverBase						= 2,	// 2 = alpha blend detail over base
			StraightFade							= 3,	// 3 = straight fade between base and detail.
			BaseAlphaBlend							= 4,	// 4 = use base alpha for blend over detail
			AddDetailColorPostLighting				= 5,	// 5 = add detail color post lighting
			CombineRgbAdditiveSelfIllumThesholdFade	= 6,	// 6 = TCOMBINE_RGB_ADDITIVE_SELFILLUM_THRESHOLD_FADE 6
			BaseAlphaChannelSelect					= 7,	// 7 = use alpha channel of base to select between mod2x channels in r+a of detail
			Multiply								= 8,	// 8 = multiply
			BaseAlphaChannelMaskBase				= 9,	// 9 = use alpha channel of detail to mask base
			SelfShadowBumpModulation				= 10,	// 10 = use detail to modulate lighting as an ssbump
			SelfShadowBumpAlbedo					= 11,	// 11 = detail is an ssbump but use it as an albedo. shader does the magic here - no user needs to specify mode 11
			NoDetailTexture							= 12	// 12 = there is no detail texture
		}
		public DetailBlendModeType? DetailBlendMode;

		public string       EnvMapTextureName;
		public string       EnvMapMaskTextureName;
		public RGBColor		EnvMapTint;
		public Vector3?		EnvMapContrast;
		/// <summary>$fresnelreflection: LightmappedGeneric's reflection head-on, 1 (the default) meaning no Fresnel falloff</summary>
		public float?		FresnelReflection;
		/// <summary>$envmapfresnel: how much the skin shader shapes its reflection by $phongfresnelranges</summary>
		public float?		EnvMapFresnel;
		public bool?		InvertPhongMask;
		public Vector3?		EnvMapSaturation;
		public int?			EnvMapMode;

		public string       BlendModulateTextureName;
		/// <summary>$maskedblending - blend the second layer by the modulate texture's green channel, not by the
		/// vertex alpha.</summary>
		public bool?        MaskedBlending;
		/// <summary>$blendmasktransform - the texture coordinate transform of $blendmodulatetexture.</summary>
		public Matrix4x4?   BlendMaskTransform;
		/// <summary>$bumptransform - the texture coordinate transform of $bumpmap.</summary>
		public Matrix4x4?   BumpTransform;

		public bool?        Translucent;
		public float?		Additive;		
		public bool?        NoCull;
		/// <summary>$nofog - the material is not fogged. MATERIAL_VAR_NOFOG (imaterial.h, 1 &lt;&lt; 14); the public
		/// SDK sets it on the sky (sky_dx9, sky_hdr_dx9) and on debug wireframe, i.e. surfaces beyond the fog's reach
		/// or not part of the world at all.</summary>
		public bool?        NoFog;
		/// <summary>$halflambert - diffuse is (N*L * 0.5 + 0.5)^2 rather than max(N*L, 0), which lets light wrap round the
		/// dark side (CosineTermInternal, common_vs_fxc.h).</summary>
		public bool?        HalfLambert;

		public float?       AlphaTestReference;
		public bool?		AlphaTest;

		/// <summary><c>$decalscale</c>: a decal's size is its base texture's size times this (1 when unset).</summary>
		public float?       DecalScale;


		public bool HaveCutout { get { return AlphaTest.HasValue && AlphaTest.Value; } }
		public bool HaveTranslucency { get { return Translucent.HasValue && Translucent.Value; } }
		public bool HaveAdditiveBlending { get { return Additive.HasValue && (Additive.Value > 0); } }
		public bool HaveTransparency { get { return HaveTranslucency || HaveAdditiveBlending || HaveCutout; } }



		/// <summary>
		/// This material as vbsp gives it to a brush face that is not a displacement: LightmappedGeneric with
		/// the second layer's keys removed ($basetexture2, $bumpmap2, $blendmodulatetexture - vbsp's
		/// worldvertextransitionfixup.cpp writes it out as "&lt;material&gt;_wvt_patch"), so the face shows the
		/// first layer only. A shallow copy: nothing on a VMT is changed after it is read.
		/// </summary>
		public VMT WithoutSecondLayer()
		{
			var copy = (VMT)MemberwiseClone();
			copy.MaterialTypeName         = "LightmappedGeneric";
			copy.BaseTexture2Name         = null;
			copy.BumpMap2Name             = null;
			copy.BlendModulateTextureName = null;
			return copy;
		}

		public void GetAllTextureNames(HashSet<string> outputTextureNames)
		{
			if (BaseTextureName != null) outputTextureNames.Add(BaseTextureName);
			if (BaseTexture2Name != null) outputTextureNames.Add(BaseTexture2Name);
			if (BumpMapName != null) outputTextureNames.Add(BumpMapName);
			if (BumpMap2Name != null) outputTextureNames.Add(BumpMap2Name);
			if (BumpMap3Name != null) outputTextureNames.Add(BumpMap3Name);
			if (NormalMapName != null) outputTextureNames.Add(NormalMapName);

			if (SelfIlluminationMask != null) outputTextureNames.Add(SelfIlluminationMask);
			if (SelfIlluminationTexture != null) outputTextureNames.Add(SelfIlluminationTexture);
			if (PhongWarpTextureName != null) outputTextureNames.Add(PhongWarpTextureName);
			if (IrisTextureName != null) outputTextureNames.Add(IrisTextureName);
			if (CorneaTextureName != null) outputTextureNames.Add(CorneaTextureName);
			if (AmbientOcclusionTextureName != null) outputTextureNames.Add(AmbientOcclusionTextureName);
			if (PhongExponentTextureName != null) outputTextureNames.Add(PhongExponentTextureName);
			if (DetailTextureName != null) outputTextureNames.Add(DetailTextureName);
			if (BlendModulateTextureName != null) outputTextureNames.Add(BlendModulateTextureName);
			if (EnvMapMaskTextureName != null) outputTextureNames.Add(EnvMapMaskTextureName);
			if (EnvMapTextureName != null) outputTextureNames.Add(EnvMapTextureName);
		}

		public static VMT Read(Stream stream)
		{
			var vmfString = TextParser.LoadStreamAsString(stream);
			try
			{
				return ParseString(vmfString);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + $".\n" + TextParser.AddLineNumbers(vmfString));
				return null;
			}
		}

		static VMT ParseString(string text)
		{
			TextParser materialFile = TextParser.ParseString(text);
			if (materialFile == null)
			{
				Debug.LogError($"materialFile == null");
				return null;
			} 
			if (materialFile.Properties.Length != 1)
			{
				Debug.LogError($"materialFile.Properties.Length != 1");
				return null;
			}


			var vmfMaterial	= new VMT();
			vmfMaterial.Color = UnityEngine.Color.white;
			vmfMaterial.MaterialTypeName = materialFile.Properties[0].Name;
			var properties	= materialFile.Properties[0].Children;
			if (properties != null &&
				properties.Length > 0)
			{
				for (var i = 0; i < properties.Length; i++)
				{
					var property = properties[i];
					// a key that is commented out
					if (property.Name.StartsWith("//") ||
						property.Name.StartsWith("\\\\"))
						continue;
					switch (property.Name.ToLowerInvariant())
					{
						case "shadername":

						case "water_dx60":
						case "water_dx80":
						case "water_dx81":
						case "water_dx90":
						case "<dx90":
						case ">=dx90":
						case ">=dx90_20b":
						case "<dx90_20b":
						case "gpu<1":
						case "gpu<2?$blendframes":
						case "gpu<2?$depthblend":
						case "refract_dx60":
						case "refract_dx80":
						case "core_dx70":
						case "core_dx80":
						case "eyes_dx8":
						case "lightmappedgeneric_dx6":
						case "lightmappedgeneric_dx8":
						case "lightmappedgeneric_dx9":
						case "lightmappedgeneric_hdr_dx9":
						case "lightmappedgeneric_nobump_dx8":
						case "modulate_dx6":
						case "screenspace_general_dx8":
						case "unlitgeneric_dx6":
						case "unlitgeneric_hdr_dx9":
						case "vertexlitgeneric_dx8":
						case "vertexlitgeneric_hdr_dx9":

						case "!360?$allowalphatocoverage":
						case "!srgb_pc?$outputintensity":
						case "!$flashlightnolambert":
						case "!lowfill?$depthblend":
						case "!lowfill?$endfadesize":
						case "!lowfill?$startfadesize":
						case "!srgb?$overbrightfactor":

						case "360?$color2":
						case "360?$linearwrite":
						case "360?$gammacolorread":
						case "360?$basetexture":
						case "360?$outputintensity":
						case "sonyps3?$outputintensity":
						case "srgb_pc?$outputintensity":
						case "srgb?$basetexture":
						case "srgb?$color2":
						case "srgb?$fogcolor":

						case "???$selfillum???":
						case "lowfill?$blendframes":
						case "lowfill?$depthblend":
						case "lowfill?$endfadesize":
						case "lowfill?$maxfadesize":
						case "lowfill?$minfadesize":
						case "lowfill?$startfadesize":

						case "%compile2dsky":
						case "%compileblocklos":
						case "%compileclip":
						case "%compiledetail":
						case "%compilefog":
						case "%compilehint":
						case "%compileinvisible":
						case "%compileladder":
						case "%compilenochop":
						case "%compilenodraw":
						case "%compilenolight":
						case "%compilenonsolid":
						case "%compilenpcclip":
						case "%compileorigin":
						case "%compilepassbullets":
						case "%compileplayercontrolclip":
						case "%compileskip":
						case "%compilesky":
						case "%compileslime":
						case "%compiletrigger":
						case "%compilewater": // int 
						case "%compilewet":
						case "%detailtype":
						case "%detailtype2":
						case "%keywords"://string
						case "%keyworkds":
						case "%noportal":
						case "%noToolTexture":
						case "%notooltexture":
						case "%playerclip":
						case "%tooltexture":

						case "$pomsilhouettes":
						case "$minu":
						case "$maxu":
						case "$minv":
						case "$maxv":

						case "$2basetexture":
						case "$a_b_halfwidth":
						case "$a_b_noise":
						case "$a_s_halfwidth":
						case "$a_s_noise":
						case "$a_t_halfwidth":
						case "$a_threshold":
						case "$aaenable":
						case "$aainternal1":
						case "$aainternal2":
						case "$aainternal3":
						case "$abovewater":
						case "$abstmp":
						case "$addbasetexture2":
						case "$addoverblend":
						case "$addself":
						case "$albedo":
						case "$ambientocclusion":
						case "$ambientocclusiontexture":
						case "$ambientonly":
						case "$angle":
						case "$animatedtextureframenumvar":
						case "$animatedtextureframerate":
						case "$animatedtexturevar":
						case "$basealmapalphaenvmapmask":
						case "$baseapalphaenvmapmask":
						case "$basemapluminancephongmask":
						case "$basetexture3":
						case "$basetexturelow":
						case "$basetexturetransform2":
						case "$basettexture":
						case "$blendframes":
						case "$blendmodulate":
						case "$blendtintbybasealpha":
						case "$blendtintcoloroverbase":
						case "$blinkmulti":
						case "$blinkoff":
						case "$blinkon":
						case "$blinkrate":
						case "$bloomamount":
						case "$bloomenable":
						case "$bloomexp":
						case "$bloomexponent":
						case "$bloomsaturation":
						case "$bloomscale":
						case "$bloomtexture":
						case "$bloomtintenable":
						case "$bloomtype":
						case "$bluramount":
						case "$blurtexture":
						case "$bottommaterial":
						case "$brightness":
						case "$bumpbasetexture2withbumpmap":
						case "$bumpoffset":
						case "$bumpscale":
						case "$bumpstretch":
						case "$bumpmaptransform":
						case "$bumpwrinkle":
						case "$burn_grad":
						case "$burn_noise":
						case "$c0_x":
						case "$c0_y":
						case "$c0_z":
						case "$c1_x":
						case "$c2_x":
						case "$c2_y":
						case "$center":
						case "$charge":
						case "$chargeint":
						case "$chargerate":
						case "$chargereset":
						case "$chargestart":
						case "$chromatic_cubic_distortion":
						case "$chromatic_dispertionby":
						case "$chromatic_dispertionrc":
						case "$chromatic_enable":
						case "$chromatic_lens_distortion":
						case "$chromatic_scale":
						case "$chromatic_strength":
						case "$clamps":
						case "$clampt":
						case "$clientshader":
						case "$cloakfactor":
						case "$cloakpassenabled":
						case "$cloudalphatexture":
						case "$cloudbrightness":
						case "$cloudcolour":
						case "$colcorrect_defaultweight":
						case "$colcorrect_lookupweights":
						case "$colcorrect_numlookups":
						case "$colcorrectenable":
						case "$color_flow_uvscale":
						case "$color_ring_inner":
						case "$color_ring_inner_intensity":
						case "$color_ring_outer":
						case "$color_ring_outer_intensity":
						case "$color2base":
						case "$colormasktexture":
						case "$colormodenabled":
						case "$colortint":
						case "$colourbase":
						case "$combine_mode":
						case "$comparez":
						case "$corecolortexture":
						case "$coreglow1":
						case "$coreglow2":
						case "$crackmaterial":
						case "$csmdepthatlassampler":
						case "$cstrike":
						case "$cull":
						case "$curr":
						case "$darkpass":
						case "$darkpassdimscale":
						case "$darkpassluminancepow":
						case "$debug":
						case "$decalfadeduration":
						case "$decalfadetime":
						case "$decalsecondpass":
						case "$decay":
						case "$decayrate":
						case "$density":
						case "$depthblend":
						case "$depthblendscale":
						case "$depthtest":
						case "$detail2":
						case "$detailblendfactor3":
						case "$detailframe":
						case "$detailtexturetransform":
						case "$detailtint":
						case "$diameter":
						case "$dirttexture":
						case "$disable_color_writes":
						case "$disperserate":
						case "$distance_alpha":
						case "$distancealpha":
						case "$distancealphafromdetail":
						case "$distanceclamped":
						case "$distanceinverted":
						case "$dmax":
						case "$dmin":
						case "$dof_depth_texture":
						case "$dof_enable":
						case "$dof_parms":
						case "$dof_pass":
						case "$dpscale":
						case "$dtrail_color":
						case "$dtrail_fade":
						case "$dtrail_life":
						case "$dtrail_shrink":
						case "$dtrail_textile":
						case "$dtrail_width":
						case "$dualsequence":
						case "$dudvframe":
						case "$dudvmap":
						case "$edge_softness":
						case "$edgesoftnessend":
						case "$edgesoftnessstart":
						case "$emissiveblendbasetexture":
						case "$emissiveblendenabled":
						case "$emissiveblendflowtexture":
						case "$emissiveblendscrollvector":
						case "$emissiveblendstrength":
						case "$emissiveblendstrength1":
						case "$emissiveblendstrength2":
						case "$emissiveblendtexture":
						case "$emissiveblendtint":
						case "$emissiveblendtintbase":
						case "$emmissive":
						case "$enable_blending":
						case "$endalpha":
						case "$endfadesize":
						case "$entityorigin":
						case "$envcontrast":
						case "$envmap2":
						case "$envmapcameraspace":
						case "$envmapfalloff":
						case "$envmapframe":
						case "$envmapfresnelminmaxexp":
						case "$envmapmask2":
						case "$envmapmaskframe":
						case "$envmapmaskscale":
						case "$envmapmasktransform":
						case "$envmapsphere": //int
						case "$exp1":
						case "$exp2":
						case "$exposure":
						case "$exposure_texture":
						case "$eyeorigin":
						case "$eyeup":
						case "$fade_distance":
						case "$fade_min":
						case "$fade_scale":
						case "$fadedistance":
						case "$far_alpha":
						case "$fbtexture":
						case "$final_distance_alpha":
						case "$flare_chroma_distortionx":
						case "$flare_chroma_distortiony":
						case "$flare_chroma_distortionz":
						case "$flare_dispersal":
						case "$flare_halo_width":
						case "$flashlightnolambert":
						case "$flat":
						case "$flatspeed":
						case "$flow_bumpstrength":
						case "$flow_color":
						case "$flow_debug":
						case "$flow_lerpexp":
						case "$flow_noise_scale":
						case "$flow_noise_texture":
						case "$flow_timeintervalinseconds":
						case "$flow_timescale":
						case "$flow_uvscrolldistance":
						case "$flow_vortex_color":
						case "$flow_vortex_size":
						case "$flow_worlduvscale":
						case "$flowbounds":
						case "$flowmap": //texture effects/fizzler_flow
						case "$flowmapscrollrate":
						case "$flowmaptexcoordoffset":
						case "$forcerefract":
						case "$frameminusten":
						case "$freeze":
						case "$fresnelpower":
						case "$gammacolorread":
						case "$gbuffer_force":
						case "$glassenvmap":
						case "$glassenvmaptint":
						case "$glint":
						case "$glintu":
						case "$glintv":
						case "$glow":
						case "$glowalpha":
						case "$glowcolor":
						case "$glowend":
						case "$glowstart":
						case "$glowx":
						case "$glowy":
						case "$gnoise":
						case "$groundmax":
						case "$groundmin":
						case "$groupbame":
						// $halflambert is parsed for real further down; only its gbuffer variant is ignored
						case "$halflambert_gbuffer_off":
						case "$halfwidth":
						case "$hdrbasetexture":
						case "$hdrcompressedtexture":
						case "$heightmap":
						case "$highblink":
						case "$horizontal_scale":
						case "$hundred":
						case "$ignorevertexcolors":
						case "$ignorez":
						case "$inner_ring_alpha_end":
						case "$inner_ring_alpha_start":
						case "$inner_ring_min_lerp_delta":
						case "$intro":
						case "$irisframe":
						case "$irisu":
						case "$irisv":
						case "$j_b_halfwidth":
						case "$j_b_noise":
						case "$j_basescale":
						case "$j_s_halfwidth":
						case "$j_s_noise":
						case "$j_t_halfwidth":
						case "$j_threshold":
						case "$jumpchance":
						case "$jumpchancethreshold":
						case "$jumpdistance":
						case "$kernel":
						case "$largeamount":
						case "$leakamount":
						case "$leakcolor":
						case "$leakforce":
						case "$leaknoise":
						case "$lightpass":
						case "$linearread_basetexture":
						case "$linearread_texture1":
						case "$linearread_texture2":
						case "$linearwrite":
						case "$lowblink":
						case "$lowqualityflashlightshadows":
						case "$lumblendfactor2":
						case "$lumblendfactor3":
						case "$lumblendfactor4":
						case "$maskscale":
						case "$matchinverted":
						case "$material":
						case "$maxlight":
						case "$maxlumframeblend1":
						case "$maxlumframeblend2":
						case "$maxreflectivity":
						case "$maxsize":
						case "$mean":
						case "$minlight":
						case "$minphase1":
						case "$minphase2":
						case "$minreflectivity":
						case "$minsize":
						case "$mistbasebright":
						case "$mistbrightmulti":
						case "$mistbrightness":
						case "$mistcolour":
						case "$mistrotaterate":
						case "$mistspeed":
						case "$mistspeedmulti":
						case "$mistspeedneg":
						case "$mistwobble":
						case "$mod":
						case "$mod2x":
						case "$model":
						case "$modelmaterial":
						case "$modulate":
						case "$modulate_intensity":
						case "$moss_angle_falloff":
						case "$moss_angle_phi":
						case "$moss_angle_theta":
						case "$moss_blend_factor":
						case "$moss_enable":
						case "$moss_ref_direction":
						case "$moss_scale":
						case "$moss_scale_turn_on_absolute":
						case "$moss_texture":
						case "$motionblurinternal":
						case "$moveresult":
						case "$multipass":
						case "$multiplyby_max_hdr_overbright":
						case "$multiplybyalpha":
						case "$multiplybycolor":
						case "$near_alpha":
						case "$no_draw":
						case "$no_fullbright":
						case "$noalphamod":
						case "$nocompress":
						case "$nodecal":
						case "$nodiffusebumplighting":
						case "$noenvmapmip":
						case "$noise_alpha":
						case "$noise_enable":
						case "$noise_luminance_weight":
						case "$noise_range":
						case "$noise_strength":
						case "$noise_texture":
						case "$noisechoice":
						case "$nojump":
						case "$nolod":
						case "$nomip":
						case "$nooverbright":
						case "$normalmap2":
						case "$normalmapalpha":
						case "$normalmapalphaenvmapmask2":
						case "$normalmapenvmapmask":
						case "$noscale":
						case "$nosrgb":
						case "$nowritez":
						case "$offset":
						case "$offsetx":
						case "$one":
						case "$opaque_distance":
						case "$opaquetexture":
						case "$orientation":
						case "$outer_ring_alpha_end":
						case "$outer_ring_alpha_start":
						case "$outer_ring_min_lerp_delta":
						case "$outline":
						case "$outlinealpha":
						case "$outlinecolor":
						case "$outlineend0":
						case "$outlinestart0":
						case "$overbrightfactor":
						case "$parallaxmap":
						case "$parallaxmapscale":
						case "$perparticleoutline":
						case "$phongdisablehalflambert":
						case "$pixshader":
						case "$player_distance":
						case "$playerdistance":
						case "$playerdistance2":
						case "$playerproximity1":
						case "$playerunclamped":
						case "$playerview1":
						case "$polyoffset":
						case "$pommaxsamples":
						case "$pomminsamples":
						case "$pomscale":
						case "$pos":
						case "$powerfunction":
						case "$primarycolor":
						case "$ps_mode":
						case "$pseudotranslucent":
						case "$pulsate_alpha":
						case "$radius_portal_core":
						case "$radius_ring_inner":
						case "$radius_ring_outer":
						case "$raytracesphere":
						case "$receiveflashlight":
						case "$reflectentities":
						case "$reflectivity":
						case "$refractionamount":
						case "$refracttinttexture":
						case "$rgb_thresholda":
						case "$rgb_thresholdb":
						case "$rgb_thresholdg":
						case "$rgb_thresholdr":
						case "$rimboost":
						case "$rimexponent":
						case "$saturation":
						case "$scale":
						case "$scale2":
						case "$scaleedgesoftnessbasedonscreenres":
						case "$scaleoutlinesoftnessbasedonscreenres":
						case "$scanlinecolorboost":
						case "$scanlinesizeratio":
						case "$scanlinetexture":
						case "$scanlineverticalscale":
						case "$scanlineverticalscroll":
						case "$scroll":
						case "$scrollrateresult":
						case "$seamless_base":
						case "$seamless_detail":
						case "$seamless_scale":
						case "$secondarycolor":
						case "$sellillum":
						case "$sequence_blend_mode":
						case "$shadername":
						case "$sharpness":
						case "$sheenindex":
						case "$sheenmap":
						case "$sheenmapmask":
						case "$sheenmapmaskframe":
						case "$sheenmaptint":
						case "$sheenpassenabled":
						case "$silhouettecolor":
						case "$silhouettethickness":
						case "$sineperiodx":
						case "$sineperiodxmulti":
						case "$sineperiody":
						case "$sineperiodymulti":
						case "$sinex":
						case "$siney":
						case "$single_sample":
						case "$size":
						case "$slide":
						case "$smallamount":
						case "$softedges":
						case "$softwareskin":
						case "$solidtexture":
						case "$sourcemrtrendertarget":
						case "$specmap_texture":
						case "$specularcolor":
						case "$speculargloss":
						case "$spheretexkillcombo":
						case "$splinetype":
						case "$spriteorientation":
						case "$spriteorigin":
						case "$spriterendermode":
						case "$spritescale":
						case "$spritesize":
						case "$startfadesize":
						case "$starttime":
						case "$steps":
						case "$stretch":
						case "$subdivsize":
						case "$sunposition":
						case "$surfaceprop":
						case "$surfaceprop1":
						case "$surfacepro2":
						case "$surfaceprop2":
						case "$surfaceprop3":
						case "$surfaceprop4":
						case "$surfacepro4p":
						case "$surfaceproperty":
						case "$sval":
						case "$switch":
						case "$teammatch":
						case "$temp":
						case "$temp1":
						case "$temp2":
						case "$tempmax":
						case "$tempmin":
						case "$tempvec":
						case "$ten":
						case "$tertiarycolor":
						case "$tex_cube":
						case "$tex2offset":
						case "$tex2scale":
						case "$texoffset":
						case "$texs0":
						case "$texscale":
						case "$texture1":
						case "$texture1_blendend":
						case "$texture1_blendmode":
						case "$texture1_blendstart":
						case "$texture1_bumpblendfactor":
						case "$texture1_lumend":
						case "$texture1_lumstart":
						case "$texture1_uvscale":
						case "$texture2_blendend":
						case "$texture2_blendmode":
						case "$texture2_blendstart":
						case "$texture2_bumpblendfactor":
						case "$texture2_lumend":
						case "$texture2_lumstart":
						case "$texture2_uvscale": //float2
						case "$texture2blendmode":
						case "$texture2scale":
						case "$texture2transform":
						case "$texture2z_lumend":
						case "$texture3":
						case "$texture3_blen`dstart":
						case "$texture3_blendend":
						case "$texture3_blendstart":
						case "$texture3_bumpblendfactor":
						case "$texture3_lumend":
						case "$texture3_lumstart":
						case "$texture3_uvscale":
						case "$texture4_blendend":
						case "$texture4_blendmode":
						case "$texture4_blendstart":
						case "$texture4_bumpblendfactor":
						case "$texture4_lumend":
						case "$texture4_lumstart":
						case "$texture4_uvscale":
						case "$time":
						case "$timer":
						case "$tint":
						case "$tinta":
						case "$tintb":
						case "$tintc":
						case "$tinttemp":
						case "$tmp1":
						case "$tmp2":
						case "$tmp3":
						case "$tmp4":
						case "$tmp5":
						case "$tooltexture":
						case "$translate":
						case "$translate1":
						case "$translate2":
						case "$translucency":
						case "$transluscent":
						case "$transoffset":
						case "$transx":
						case "$transy":
						case "$treesway":
						case "$treeswayfalloffexp":
						case "$treeswayheight":
						case "$treeswayradius":
						case "$treeswayscrumblefalloffexp":
						case "$treeswayscrumblefrequency":
						case "$treeswayscrumblespeed":
						case "$treeswayscrumblestrength":
						case "$treeswayspeed":
						case "$treeswayspeedhighwindmultiplier":
						case "$treeswayspeedlerpend":
						case "$treeswayspeedlerpstart":
						case "$treeswaystartheight":
						case "$treeswaystartradius":
						case "$treeswaystrength":
						case "$underwateroverlay":
						case "$use_in_fillrate_mode":
						case "$vertical_scale":
						case "$viewmodelhands":
						case "$vignette_min_bright":
						case "$vignette_power":
						case "$warpindex_diff":
						case "$warpindex_spec":
						case "$warpparam":
						case "$waterbasefactor":// float
						case "$waterbasemovementdist": //float
						case "$waterbasemovementfreq": //float
						case "$watercolor": // color
						case "$waterdepth": // float
						case "$watermurkiness":// float
						case "$waterspecularmax": // float
						case "$waterspecularmin": // float
						case "$watertimefreq1": // float
						case "$watertimefreq2": // float
						case "$waterwaveheight": //float
						case "$waterwavelength": // float
						case "$wave":
						case "$waves_freq":
						case "$waves_rot_speed":
						case "$waves_size_inner_core":
						case "$waves_size_inner_core_const_a":
						case "$waves_size_override_const_a":
						case "$waves_size_ring_inner":
						case "$waves_size_ring_inner_const_a":
						case "$waves_size_ring_outer":
						case "$waves_size_ring_outer_const_a":
						case "$web_burn_factor":
						case "$web_burn_time":
						case "$web_glow_color":
						case "$web_glow_threshold":
						case "$web_mask_texture":
						case "$web_shader":
						case "$weight":
						case "$wetbrightnessfactor":
						case "$woodcut":
						case "$wrinkle":
						case "$writealpha":
						case "$writedepth":
						case "$writez":
						case "$x360appchooser":
						case "$xo_b_halfwidth":
						case "$xo_b_noise":
						case "$xo_s_halfwidth":
						case "$xo_s_noise":
						case "$xo_t_halfwidth":
						case "$xo_threshold":
						case "$zero":
						case "$znearer":
						case "$zoomanimateseq2":
						case "c0_x":
						case "c0_y":
						case "c0_z":
						case "ignorez":
						case "nodecal":
						case "nomip":
						case "normalmapalphaenvmapmask":
						{
							// no documentation?
							break;
						}

						case "$basenormalmap3":
						case "$basenormalmap4":
						case "$basetexture4":
						case "$basetexturetransform":
						case "$cloudscale":
						case "$detailblendfactor2":
						case "$detailblendfactor4":
						case "$envmapfrensel":
						case "$flow_normaluvscale":
						case "$outlineend1":
						case "$outlinestart1":
						case "$texture3_blendmode":
						case "vertexlitgeneric_dx9":
						case "$vertexfog":
						case "$vertextcolor":
						case "$vertextransform":
						case "$vertexcolors":
						case "$vertexcolormodulate":
						{
							// no documentation?
							break;
						}


						case "$envmap": { vmfMaterial.EnvMapTextureName = property.Value; break; }
						case "$envmapmask": { vmfMaterial.EnvMapMaskTextureName = property.Value; break; }
						case "$envmaptint": { vmfMaterial.EnvMapTint = TextParser.ParseColor(property.Value); break; }

						// A scalar or a vector, as the material system reads both into a vector parameter
						case "$envmapcontrast": { vmfMaterial.EnvMapContrast = ToVector(TextParser.ParseColor(property.Value)); break; }
						case "$fresnelreflection": { TryParseFloatProperty(property, ref vmfMaterial.FresnelReflection); break; }
						case "$envmapfresnel": { TryParseFloatProperty(property, ref vmfMaterial.EnvMapFresnel); break; }
						case "$invertphongmask": { TryParseBoolProperty(property, ref vmfMaterial.InvertPhongMask); break; }
						case "$envmapsaturation": { TryParseVector3Property(property, ref vmfMaterial.EnvMapSaturation); break; }
						case "$envmapmode": { TryParseIntProperty(property, ref vmfMaterial.EnvMapMode); break; }

						case "$detail": { vmfMaterial.DetailTextureName = property.Value; break; }

						case "$detailscale2":
						{
							// no documentation?
							break;
						}

						case "$detailscale": { TryParseVector2Property(property, ref vmfMaterial.DetailScale); break; }
						case "$detailblendfactor": { TryParseFloatProperty(property, ref vmfMaterial.DetailBlendFactor); break; }
						case "$detailblendmode": { TryParseEnumProperty(property, ref vmfMaterial.DetailBlendMode); break; }


						case "$translucent": { TryParseBoolProperty(property, ref vmfMaterial.Translucent); break; }

						case "$additive": { TryParseFloatProperty(property, ref vmfMaterial.Additive); break; }

						case "$decal":
						{
							float? decal = null;
							TryParseFloatProperty(property, ref decal);
							if (decal == null || decal != 1.0f)
							{
								Debug.Log("Unknown $decal value");
								break;
							}

							vmfMaterial.AlphaTest = true;
							vmfMaterial.AlphaTestReference = 0.5f;
							break;
						}

						case "$nocull": { TryParseBoolProperty(property, ref vmfMaterial.NoCull); break; }
						case "$nofog": { TryParseBoolProperty(property, ref vmfMaterial.NoFog); break; }
						case "$halflambert": { TryParseBoolProperty(property, ref vmfMaterial.HalfLambert); break; }

						case "$blendmodulatetexture": { vmfMaterial.BlendModulateTextureName = property.Value; break; }
						case "$maskedblending": { TryParseBoolProperty(property, ref vmfMaterial.MaskedBlending); break; }
						case "$blendmasktransform": { vmfMaterial.BlendMaskTransform = TextParser.ParseTextureTransform(property.Value); break; }
						case "$bumptransform": { vmfMaterial.BumpTransform = TextParser.ParseTextureTransform(property.Value); break; }

						case "$color": { vmfMaterial.Color = TextParser.ParseColor(property.Value); break; }
						// '.485 .485 .485'. '[1.1 0.7 0]'. '[3.2 3.2 3.2]'. '{255 80 32}'. '{68.0 53.0 59.0 $model 1'. '3 3 3'.
						case "$color2": { vmfMaterial.Color2 = TextParser.ParseColor(property.Value); break; }
						case "$vertexcolor": { TryParseBoolProperty(property, ref vmfMaterial.VertexColor); break; }
						case "$vertexalpha": { TryParseBoolProperty(property, ref vmfMaterial.VertexAlpha); break; }

						case "$alpha":
						case "srgb?$alpha": { TryParseFloatProperty(property, ref vmfMaterial.Alpha); break; }

						case "$allowalphatocoverage":
						case "$alphatest2":
						case "$alphatest2_texture":
						case "$alpha_bias":
						case "$alphatested":
						case "$alpharesult":
						case "$alpharesultmin":
						case "$alpharesultmax":
						case "$alphaenvmapmask":
						case "$alpha_blend":
						case "$showalpha":
						{
							// no documentation?
							break;
						}

						case "$alphatestreference": { TryParseFloatProperty(property, ref vmfMaterial.AlphaTestReference); break; }
						case "$decalscale": { TryParseFloatProperty(property, ref vmfMaterial.DecalScale); break; }
						case "$alphatest": { TryParseBoolProperty(property, ref vmfMaterial.AlphaTest); break; }

						case "$frame": { TryParseIntProperty(property, ref vmfMaterial.BaseTextureFrame); break; }
						case "$basetexture": { vmfMaterial.BaseTextureName = property.Value; break; }
						case "$texture2":
						case "$basetexture2": { vmfMaterial.BaseTexture2Name = property.Value; break; }

						case "$basealphaenvmapmaskminmaxexp":
						{
							// no documentation?
							break;
						}

						case "$basealphaenvmapmask": { TryParseFloatProperty(property, ref vmfMaterial.BaseAlphaEnvMapMask); break; }

						case "$bumpframe": { TryParseIntProperty(property, ref vmfMaterial.BumpFrame); break; }
						case "$bumpamp":
						case "$bumpmap": { vmfMaterial.BumpMapName = property.Value; break; }
						case "$basenormalmap2": // Lightmapped_4WayBlend's spelling
						case "$bumpmap2": { vmfMaterial.BumpMap2Name = property.Value; break; }
						case "$bumpmap3": { vmfMaterial.BumpMap3Name = property.Value; break; }

						case "$ssbump2":
						case "$ssbumpmathfix":
						case "$ssbump": { TryParseBoolProperty(property, ref vmfMaterial.BumpSelfShadowing); break; }

						case "$normalmap": { vmfMaterial.NormalMapName = property.Value; break; }
						case "$refracttint": { vmfMaterial.RefractTint = TextParser.ParseColor(property.Value); break; }
						case "$reflecttint": { vmfMaterial.ReflectTint = TextParser.ParseColor(property.Value); break; }
						case "$fogcolor": { vmfMaterial.FogColor = TextParser.ParseColor(property.Value); break; }
						case "$refractamount": { TryParseFloatProperty(property, ref vmfMaterial.RefractAmount); break; }
						case "$reflectamount": { TryParseFloatProperty(property, ref vmfMaterial.ReflectAmount); break; }
						case "$fogstart": { TryParseFloatProperty(property, ref vmfMaterial.FogStart); break; }
						case "$fogend": { TryParseFloatProperty(property, ref vmfMaterial.FogEnd); break; }
						case "$fogenable": { TryParseBoolProperty(property, ref vmfMaterial.FogEnable); break; }
						case "$refracttexture": { vmfMaterial.RefractTextureName = property.Value; break; }
						case "$reflecttexture": { vmfMaterial.ReflectTextureName = property.Value; break; }
						case "$forcecheap": { TryParseBoolProperty(property, ref vmfMaterial.ForceCheap); break; }
						case "$forceexpensive": { TryParseBoolProperty(property, ref vmfMaterial.ForceExpensive); break; }
						case "$cheapwaterstartdistance": { TryParseFloatProperty(property, ref vmfMaterial.CheapWaterStartDistance); break; }
						case "$cheapwaterenddistance": { TryParseFloatProperty(property, ref vmfMaterial.CheapWaterEndDistance); break; }
						case "$nofresnel": { TryParseBoolProperty(property, ref vmfMaterial.NoFresnel); break; }
						case "$reflectblendfactor": { TryParseFloatProperty(property, ref vmfMaterial.ReflectBlendFactor); break; }
						case "$scroll1": { vmfMaterial.Scroll1 = TextParser.ParseVector3(property.Value); break; }
						case "$scroll2": { vmfMaterial.Scroll2 = TextParser.ParseVector3(property.Value); break; }

						case "$normalalphaenvmapmask":
						case "$normalmapalphaenvmapmask": { TryParseBoolProperty(property, ref vmfMaterial.NormalMapAlphaEnvMapMask); break; }

						case "$selfillumfresnel":
						case "$selfillumfrensel":
						case "$selfillumfrenselminmaxenp":
						case "$selfillumfresnelminmaxexp":
						case "$selfillumcolor1":
						case "$selfillumcolor2":
						case "$selfillummaskscale":
						{
							// no documentation?
							break;
						}

						case "$selfillum": { TryParseBoolProperty(property, ref vmfMaterial.SelfIllumination); break; }
						case "$selfillummask": { vmfMaterial.SelfIlluminationMask = property.Value; break; }
						case "$selfillumtint": { vmfMaterial.SelfIlluminationColor = TextParser.ParseColor(property.Value); break; }
						case "$selfillumtexture": { vmfMaterial.SelfIlluminationTexture = property.Value; break; }
						case "$selfillum_envmapmask_alpha": { TryParseFloatProperty(property, ref vmfMaterial.SelfIlluminationAlphaEnvMapMask); break; }

						case "$phong": { TryParseBoolProperty(property, ref vmfMaterial.Phong); break; }
						// EyeRefract (eye_refract.cpp). $iris is the eye's whole colour, not a detail layer.
						case "$iris": { vmfMaterial.IrisTextureName = property.Value; break; }
						case "$corneatexture": { vmfMaterial.CorneaTextureName = property.Value; break; }
						case "$ambientoccltexture": { vmfMaterial.AmbientOcclusionTextureName = property.Value; break; }
						case "$ambientocclcolor": { vmfMaterial.AmbientOcclusionColor = TextParser.ParseColor(property.Value); break; }
						case "$eyeballradius": { TryParseFloatProperty(property, ref vmfMaterial.EyeballRadius); break; }
						case "$dilation": { TryParseFloatProperty(property, ref vmfMaterial.Dilation); break; }
						case "$corneabumpstrength": { TryParseFloatProperty(property, ref vmfMaterial.CorneaBumpStrength); break; }
						case "$glossiness": { TryParseFloatProperty(property, ref vmfMaterial.Glossiness); break; }
						case "$parallaxstrength": { TryParseFloatProperty(property, ref vmfMaterial.ParallaxStrength); break; }

						case "$phongwarptexture": { vmfMaterial.PhongWarpTextureName = property.Value; break; }
						case "$phongalbedotint": { TryParseBoolProperty(property, ref vmfMaterial.PhongAlbedoTint); break; }
						case "$basemapalphaphongmask": { TryParseBoolProperty(property, ref vmfMaterial.BaseMapAlphaPhongMask); break; }
						case "$lightwarptexture": { vmfMaterial.LightWarpTextureName = property.Value; break; }
						case "$rimlight": { TryParseBoolProperty(property, ref vmfMaterial.RimLight); break; }
						case "$rimlightexponent": { TryParseFloatProperty(property, ref vmfMaterial.RimLightExponent); break; }
						case "$rimlightboost": { TryParseFloatProperty(property, ref vmfMaterial.RimLightBoost); break; }
						case "$rimmask": { TryParseBoolProperty(property, ref vmfMaterial.RimMask); break; }
						case "$phongtint": { vmfMaterial.PhongTint = TextParser.ParseColor(property.Value); break; }
						case "$phongboost": { TryParseFloatProperty(property, ref vmfMaterial.PhongBoost); break; }
						case "$phongfresnelranges": { vmfMaterial.PhongFresnelRanges = TextParser.ParseVector3(property.Value); break; }

						case "$phongexponent": { TryParseFloatProperty(property, ref vmfMaterial.PhongExponentValue); break; }

						case "$phongexponentfactor": { TryParseFloatProperty(property, ref vmfMaterial.PhongExponentFactor); break; }

						case "$phongexponenttexture": { vmfMaterial.PhongExponentTextureName = property.Value; break; }

						// Material proxies animate a material at runtime. TextureScroll is simple enough to carry
						// over - a fixed rate in a fixed direction - and so is AnimatedTexture on the water's normal
						// map. The others are left at their defaults.
						case "proxies":
						{
							if (property.Children == null)
								break;
							foreach (var proxy in property.Children)
							{
								if (proxy.Children == null)
									continue;

								// CAnimatedTextureProxy steps a texture through its frames, framerate a second from the start
								if (string.Equals(proxy.Name, "animatedtexture", StringComparison.OrdinalIgnoreCase))
								{
									string animated = null;
									float frameRate = 0;
									foreach (var parameter in proxy.Children)
									{
										switch (parameter.Name.ToLowerInvariant())
										{
											case "animatedtexturevar": animated = parameter.Value?.Trim().ToLowerInvariant(); break;
											case "animatedtextureframerate": float.TryParse(parameter.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out frameRate); break;
										}
									}
									if (animated == "$normalmap")
										vmfMaterial.NormalMapFrameRate = frameRate;
									continue;
								}

								if (!string.Equals(proxy.Name, "texturescroll", StringComparison.OrdinalIgnoreCase))
									continue;

								string target = null;
								float rate = 0, angle = 0;
								foreach (var parameter in proxy.Children)
								{
									switch (parameter.Name.ToLowerInvariant())
									{
										case "texturescrollvar": target = parameter.Value?.Trim().ToLowerInvariant(); break;
										case "texturescrollrate": float.TryParse(parameter.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out rate); break;
										case "texturescrollangle": float.TryParse(parameter.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out angle); break;
									}
								}

								// CTextureScrollMaterialProxy offsets s by cos(angle) and t by sin(angle), each
								// times rate and time.
								var radians = angle * Math.PI / 180.0;
								var scroll = new Vector2((float)(Math.Cos(radians) * rate), (float)(Math.Sin(radians) * rate));
								if (target == "$basetexturetransform")
									vmfMaterial.BaseTextureScroll = scroll;
								else if (target == "$texture2transform")
									vmfMaterial.Texture2Scroll = scroll;
								else if (target == "$bumptransform")
									vmfMaterial.BumpTextureScroll = scroll;
							}
							break;
						}

						default:
						{
							ShowVMFMaterialPropertyError(property);
							break;
						}
					}
				}
			}
			return vmfMaterial;
		}

		private static void ShowVMFMaterialPropertyError(EntityHierarchyProperty property, string expected = "")
		{
			Debug.LogWarning($"Unrecognized material property '{property.Name}' with value '{property.Value}'. {expected}");
		}

		private static bool TryParseFloatProperty(EntityHierarchyProperty property, ref float? result, bool showErrorWhenNotFound = true)
		{
			if (!string.IsNullOrWhiteSpace(property.Value))
			{
				var stringValue = property.Value.Trim();
				if (stringValue.Length >= 2 &&
					stringValue[0] == '\'' &&
					stringValue[stringValue.Length - 1] == '\'')
				{
					stringValue = stringValue.Substring(1, stringValue.Length - 2);
				}

				if (TextParser.SafeParse(stringValue, out float value))
				{
					result = value;
					return true;
				}
			}

			if (showErrorWhenNotFound)
				ShowVMFMaterialPropertyError(property, "Expected floating point value.");
			return false;
		}

		private static Vector3? ToVector(RGBColor color)
		{
			return (color == null) ? (Vector3?)null : new Vector3(color.r, color.g, color.b);
		}

		private static bool TryParseVector3Property(EntityHierarchyProperty property, ref Vector3? result, bool showErrorWhenNotFound = true)
		{
			if (!string.IsNullOrWhiteSpace(property.Value))
			{
				var stringValue = property.Value.Trim();
				if (stringValue.Length >= 2 &&
					stringValue[0] == '\'' &&
					stringValue[stringValue.Length - 1] == '\'')
				{
					stringValue = stringValue.Substring(1, stringValue.Length - 2);
				}

				if (TextParser.SafeParse(stringValue, out float value))
				{
					result = new Vector3(value, value, value);
					return true;
				}

				if (stringValue.StartsWith("["))
				{
					if (stringValue.EndsWith("]"))
						stringValue = stringValue.Substring(1, stringValue.Length - 2);
					else
						stringValue = stringValue.Substring(1);
					var strings = stringValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
					if (strings.Length == 3)
					{
						var string0 = strings[0];
						var string1 = strings[1];
						var string2 = strings[2];
						if (TextParser.SafeParse(string0, out float float1) &&
							TextParser.SafeParse(string1, out float float2) &&
							TextParser.SafeParse(string2, out float float3))
						{
							result = new Vector3(float1, float2, float3);
							return true;
						}
					}
				}
			}

			if (showErrorWhenNotFound)
				ShowVMFMaterialPropertyError(property, "Expected floating point value.");
			return false;
		}

		private static bool TryParseVector2Property(EntityHierarchyProperty property, ref Vector2? result, bool showErrorWhenNotFound = true)
		{
			if (!string.IsNullOrWhiteSpace(property.Value))
			{
				var stringValue = property.Value.Trim();
				if (stringValue.Length >= 2 &&
					stringValue[0] == '\'' &&
					stringValue[stringValue.Length - 1] == '\'')
				{
					stringValue = stringValue.Substring(1, stringValue.Length - 2);
				}

				if (TextParser.SafeParse(stringValue, out float value))
				{
					result = new Vector2(value, value);
					return true;
				}

				if (stringValue.StartsWith("["))
				{
					if (stringValue.EndsWith("]"))
						stringValue = stringValue.Substring(1, stringValue.Length - 2);
					else
						stringValue = stringValue.Substring(1);
					var strings = stringValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
					if (strings.Length == 2)
					{
						var string0 = strings[0];
						var string1 = strings[1];
						if (TextParser.SafeParse(string0, out float float1) &&
							TextParser.SafeParse(string1, out float float2))
						{
							result = new Vector2(float1, float2);
							return true;
						}
					}
				}
			}

			if (showErrorWhenNotFound)
				ShowVMFMaterialPropertyError(property, "Expected floating point value.");
			return false;
		}

		private static bool TryParseIntProperty(EntityHierarchyProperty property, ref int? result, bool showErrorWhenNotFound = true)
		{
			if (!string.IsNullOrWhiteSpace(property.Value))
			{
				var stringValue = property.Value.Trim();
				if (stringValue.Length >= 2 &&
					stringValue[0] == '\'' &&
					stringValue[stringValue.Length - 1] == '\'')
				{
					stringValue = stringValue.Substring(1, stringValue.Length - 2);
				}

				if (!string.IsNullOrEmpty(stringValue))
				{
					if (Int32.TryParse(stringValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
					{
						result = value;
						return true;
					}
				}
			}

			if (showErrorWhenNotFound)
				ShowVMFMaterialPropertyError(property, "Expected integer value.");
			return false;
		}

		private static bool TryParseEnumProperty<T>(EntityHierarchyProperty property, ref T? result, bool showErrorWhenNotFound = true) 
			where T : struct
		{
			if (!string.IsNullOrWhiteSpace(property.Value))
			{
				var stringValue = property.Value.Trim();
				if (stringValue.Length >= 2 &&
					stringValue[0] == '\'' &&
					stringValue[stringValue.Length - 1] == '\'')
				{
					stringValue = stringValue.Substring(1, stringValue.Length - 2);
				}

				if (!string.IsNullOrEmpty(stringValue))
				{
					if (Int32.TryParse(stringValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
					{
						result = (T)Enum.ToObject(typeof(T), value);
						return true;
					}
				}
			}

			if (showErrorWhenNotFound)
				ShowVMFMaterialPropertyError(property, "Expected enum of type "+typeof(T).Name+" .");
			return false;
		}

		private static bool TryParseBoolProperty(EntityHierarchyProperty property, ref bool? result, bool showErrorWhenNotFound = true)
		{
			if (string.IsNullOrWhiteSpace(property.Value))
			{
				result = true;
				return true;
			}
				
			var stringValue = property.Value.Trim();
			if (stringValue.Length >= 2 &&
				stringValue[0] == '\'' &&
				stringValue[stringValue.Length - 1] == '\'')
			{
				stringValue = stringValue.Substring(1, stringValue.Length - 2);
			}

			if (!string.IsNullOrEmpty(stringValue))
			{
				if (Int32.TryParse(stringValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
				{
					result = (value == 1);
					return true;
				}
			}

			if (showErrorWhenNotFound)
				ShowVMFMaterialPropertyError(property, "Expected boolean value.");
			return false;
		}

	}
}
