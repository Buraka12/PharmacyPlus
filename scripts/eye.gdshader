shader_type canvas_item;

uniform float aciklik : hint_range(0.0, 1.0) = 1.0; // 1 = tamamen açık, 0 = tamamen kapalı

void fragment() {
    vec2 uv = UV;
    // Merkeze göre dikey mesafe (kavisli olması için x koordinatını da hesaba katar)
    float mesafe = abs(uv.y - 0.5) * 2.0;
    float kavis = sin(uv.x * 3.14159) * 0.2; 
    
    if (mesafe + (0.2 - kavis) > aciklik) {
        COLOR = vec4(0.0, 0.0, 0.0, 1.0); // Siyah göz kapağı
    } else {
        COLOR = vec4(0.0, 0.0, 0.0, 0.0); // Şeffaf görüş alanı
    }
}