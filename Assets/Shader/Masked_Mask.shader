Shader "Masked/Mask" {
	// Depth-only mask: hides whatever is drawn after it.
	SubShader {
		Tags { "Queue" = "Geometry+10" }
		ColorMask 0
		ZWrite On
		Pass {}
	}
}
