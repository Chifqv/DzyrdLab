(() => {
  "use strict";

  document.addEventListener("click", (event) => {
    const link = event.target.closest("[data-open-post]");
    if (!link) return;

    const card = link.closest("[data-post-card]");
    const dialog = document.getElementById("post-info-dialog");
    if (!card || !dialog) return;

    event.preventDefault();
    const d = card.dataset;

    document.getElementById("post-info-topic").textContent = d.topic || "Материал";
    document.getElementById("post-info-title").textContent = d.title || "Без названия";
    document.getElementById("post-info-desc").textContent = d.desc || "Описание пока не добавлено.";
    document.getElementById("post-info-author").textContent = d.author || "Автор DzyrdLab";
    document.getElementById("post-info-added").textContent = d.added || "";

    const tags = document.getElementById("post-info-tags");
    tags.innerHTML = "";
    [d.type, d.gradeLabel].filter(Boolean).forEach((text) => {
      const span = document.createElement("span");
      span.className = "tag";
      span.textContent = text;
      tags.appendChild(span);
    });

    const fileBtn = document.getElementById("post-info-file");
    if (d.hasFile === "true" && d.url) {
      fileBtn.href = d.url;
      fileBtn.hidden = false;
    } else {
      fileBtn.hidden = true;
    }

    dialog.showModal();
  });

  document.getElementById("post-info-dialog")?.addEventListener("click", (event) => {
    if (event.target === event.currentTarget) event.currentTarget.close();
  });
})();
