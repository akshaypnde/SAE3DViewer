#version 330 core
out vec4 FragColor;

in vec3 FragPos;
in vec3 Normal;
in vec2 TexCoords;

// Texture samplers
uniform sampler2D texture1;
uniform samplerCube skybox;

// Lighting
uniform vec3 lightPos;
uniform vec3 viewPos;
uniform vec3 lightColor;

// Material
// 0 = textured, 1 = rough, 2 = metallic, 3 = smooth/plastic, 4 = glass
uniform int  materialType;
uniform vec3 baseColor;

void main() {
    vec3 norm      = normalize(Normal);
    vec3 viewDir   = normalize(viewPos - FragPos);
    vec3 lightDir  = normalize(lightPos - FragPos);
    vec3 halfDir   = normalize(lightDir + viewDir);

    if (materialType == 0) {
        // ------------------------------------------------------------------
        // Textured – Blinn-Phong with diffuse texture
        // ------------------------------------------------------------------
        vec3 ambient  = 0.20 * lightColor;
        float diff    = max(dot(norm, lightDir), 0.0);
        vec3 diffuse  = diff * lightColor;
        float spec    = pow(max(dot(norm, halfDir), 0.0), 32.0);
        vec3 specular = 0.5 * spec * lightColor;

        vec3 color    = texture(texture1, TexCoords).rgb;
        FragColor     = vec4((ambient + diffuse + specular) * color, 1.0);

    } else if (materialType == 1) {
        // ------------------------------------------------------------------
        // Rough – high diffuse, almost no specular, matte finish
        // ------------------------------------------------------------------
        vec3 ambient  = 0.15 * lightColor;
        float diff    = max(dot(norm, lightDir), 0.0);
        vec3 diffuse  = 0.95 * diff * lightColor;
        // Very broad, weak specular mimics micro-surface scattering
        float spec    = pow(max(dot(norm, halfDir), 0.0), 4.0);
        vec3 specular = 0.03 * spec * lightColor;

        FragColor = vec4((ambient + diffuse + specular) * baseColor, 1.0);

    } else if (materialType == 2) {
        // ------------------------------------------------------------------
        // Metallic – low diffuse, tight specular tinted by base color,
        //            strong environment reflection blended in
        // ------------------------------------------------------------------
        vec3 ambient  = 0.08 * lightColor * baseColor;
        float diff    = max(dot(norm, lightDir), 0.0);
        vec3 diffuse  = 0.25 * diff * lightColor * baseColor;
        float spec    = pow(max(dot(norm, halfDir), 0.0), 256.0);
        vec3 specular = 1.4 * spec * lightColor * baseColor;

        // Environment reflection
        vec3 reflDir  = reflect(-viewDir, norm);
        vec3 envColor = texture(skybox, reflDir).rgb;

        vec3 litColor = ambient + diffuse + specular;
        // Metals reflect ~70% of environment, tinted by the metal colour
        vec3 result   = mix(litColor, envColor * baseColor, 0.70);
        FragColor     = vec4(result, 1.0);

    } else if (materialType == 3) {
        // ------------------------------------------------------------------
        // Smooth / Plastic – strong diffuse, white specular highlight,
        //                    subtle env reflection at glancing angles
        // ------------------------------------------------------------------
        vec3 ambient  = 0.20 * lightColor;
        float diff    = max(dot(norm, lightDir), 0.0);
        vec3 diffuse  = 0.80 * diff * lightColor;
        float spec    = pow(max(dot(norm, halfDir), 0.0), 128.0);
        vec3 specular = 0.85 * spec * lightColor; // white highlight

        // Schlick fresnel for subtle rim reflection
        float F0      = 0.04;
        float fresnel = F0 + (1.0 - F0) * pow(1.0 - max(dot(viewDir, norm), 0.0), 5.0);
        vec3 reflDir  = reflect(-viewDir, norm);
        vec3 envColor = texture(skybox, reflDir).rgb;

        vec3 result   = (ambient + diffuse) * baseColor + specular;
        result        = mix(result, envColor, fresnel * 0.35);
        FragColor     = vec4(result, 1.0);

    } else if (materialType == 4) {
        // ------------------------------------------------------------------
        // Glass – physically-based Schlick fresnel blending refraction
        //         (from skybox cubemap) with reflection, plus a sharp
        //         specular highlight.  Alpha < 1 for blended transparency.
        // ------------------------------------------------------------------
        float ior      = 1.52; // crown glass
        float ratio    = 1.0 / ior;

        // Refraction through the object (uses skybox as background)
        vec3 refractDir  = refract(-viewDir, norm, ratio);
        vec3 refractColor = texture(skybox, refractDir).rgb;

        // Mirror reflection
        vec3 reflectDir  = reflect(-viewDir, norm);
        vec3 reflectColor = texture(skybox, reflectDir).rgb;

        // Schlick approximation for glass (R0 ~ 0.04 at normal incidence)
        float R0      = pow((1.0 - ior) / (1.0 + ior), 2.0);
        float cosTheta = max(dot(viewDir, norm), 0.0);
        float fresnel = R0 + (1.0 - R0) * pow(1.0 - cosTheta, 5.0);

        // Sharp specular highlight to sell the glass look
        float spec    = pow(max(dot(norm, halfDir), 0.0), 512.0);
        vec3 specular = 1.0 * spec * lightColor;

        // Mix refraction and reflection by fresnel
        vec3 glassColor = mix(refractColor, reflectColor, fresnel);
        // Stronger tint so the cube is visible even when skybox is dark/missing
        glassColor      = mix(glassColor, baseColor, 0.40);
        // Ambient term ensures a baseline icy-blue colour regardless of environment
        vec3 ambient    = 0.35 * lightColor * baseColor;
        glassColor     += ambient + specular;

        // Mostly transparent but clearly visible
        FragColor = vec4(glassColor, 0.60);

    } else {
        FragColor = vec4(baseColor, 1.0);
    }
}
