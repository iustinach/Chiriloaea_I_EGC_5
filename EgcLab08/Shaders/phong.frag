#version 330 core

// Iluminarea PHONG: aceeasi formula ca in lit.vert, calculata pentru fiecare FRAGMENT,
// cu normala interpolata (sectiunea 5.2).

in vec3 vWorldPos;
in vec3 vNormal;
in vec3 vBase;

uniform vec3 uLightPos;
uniform vec3 uLightColor;
uniform vec3 uViewPos;
uniform vec3 uAttenuation;   // P6*: (kc, kl, kq); (1, 0, 0) = fara atenuare (tasta G)
uniform bool uBlinn;         // P6*: Blinn-Phong in loc de Phong (tasta B)

uniform float uKa;
uniform float uKd;
uniform float uKs;
uniform float uShininess;

out vec4 FragColor;


void main()
{
    vec3 P = vWorldPos;
    vec3 N = normalize(vNormal);
    vec3 base = vBase;

    // Directia spre lumina si privitor
    vec3 L = normalize(uLightPos - P);
    vec3 V = normalize(uViewPos - P);

    // Componenta difuza
    float diffuse = max(dot(N, L), 0.0);

    // Componenta speculara
    float specular = 0.0;

    if (diffuse > 0.0)
    {
        if (uBlinn)
        {
            // Blinn-Phong
            vec3 H = normalize(L + V);
            specular = pow(
                max(dot(N, H), 0.0),
                4.0 * uShininess
            );
        }
        else
        {
            // Phong clasic
            vec3 R = reflect(-L, N);
            specular = pow(
                max(dot(R, V), 0.0),
                uShininess
            );
        }
    }

    // Distanta dintre punct si lumina
    float d = length(uLightPos - P);

    // Atenuarea luminii
    float attenuation = 1.0 / max(
        uAttenuation.x +
        uAttenuation.y * d +
        uAttenuation.z * d * d,
        0.0001
    );

    // Ambientul NU este afectat de atenuare
    vec3 ambient = uKa * base;

    // Difuzul si specularul sunt afectate de atenuare
    vec3 directLight =
        uKd * diffuse * base * uLightColor +
        uKs * specular * uLightColor;

    vec3 color = ambient + attenuation * directLight;

    FragColor = vec4(color, 1.0);
}

