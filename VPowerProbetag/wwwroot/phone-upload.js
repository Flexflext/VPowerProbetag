(() => {
    const maxSide = 2500;
    const input = document.getElementById("photo");
    const text = document.getElementById("photo-text");

    input.addEventListener("change", async () => {
        if (!input.files.length)
            return;

        text.textContent = "Wird übertragen ...";

        try {
            const files = new DataTransfer();
            files.items.add(await shrink(input.files[0]));
            input.files = files.files;
        } catch {
            // Dann das Original senden, der Server prüft Format und Größe.
        }

        input.form.submit();
    });

    // Nach "Zurück" im Browser soll der Knopf wieder benutzbar sein.
    window.addEventListener("pageshow", () => {
        text.textContent = "Foto aufnehmen";
        input.value = "";
    });

    async function shrink(file) {
        const url = URL.createObjectURL(file);

        try {
            const image = new Image();
            image.src = url;
            await image.decode();

            const scale = Math.min(1, maxSide / Math.max(image.naturalWidth, image.naturalHeight));
            const canvas = document.createElement("canvas");
            canvas.width = Math.round(image.naturalWidth * scale);
            canvas.height = Math.round(image.naturalHeight * scale);
            canvas.getContext("2d").drawImage(image, 0, 0, canvas.width, canvas.height);

            const blob = await new Promise(resolve => canvas.toBlob(resolve, "image/jpeg", 0.9));
            if (!blob)
                throw new Error("Bild konnte nicht verkleinert werden.");

            return new File([blob], "fahrzeugschein.jpg", { type: "image/jpeg" });
        } finally {
            URL.revokeObjectURL(url);
        }
    }
})();
