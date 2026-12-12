(() => {
    const form = document.querySelector("[data-form-khach]");
    if (!form) return;

    const danhSach = form.querySelector("[data-danh-sach-khach]");
    const them = form.querySelector("[data-them-khach]");
    const dem = form.querySelector("[data-so-khach]");
    const mau = document.getElementById("mau-khach");
    const gioiHan = Number(form.dataset.gioiHan) || Infinity;
    let coThayDoi = false;
    let dangLuu = false;

    function capNhatDanhSach() {
        Array.from(danhSach.rows).forEach((dong, i) => {
            dong.querySelector("[data-stt]").textContent = i + 1;
            for (const o of dong.querySelectorAll("[data-truong]")) {
                o.name = `Phieu.DanhSachKhach[${i}].${o.dataset.truong}`;
                o.id = `Phieu_DanhSachKhach_${i}__${o.dataset.truong}`;
            }
            dong.querySelector("[data-bo-khach]").disabled = danhSach.rows.length <= 1;
        });
        dem.textContent = danhSach.rows.length;
        them.disabled = danhSach.rows.length >= gioiHan;
    }

    them.addEventListener("click", () => {
        if (danhSach.rows.length >= gioiHan) return;
        danhSach.append(mau.content.cloneNode(true));
        coThayDoi = true;
        capNhatDanhSach();
        danhSach.rows[danhSach.rows.length - 1].querySelector("[data-truong='TenKhach']").focus();
    });
    danhSach.addEventListener("click", (event) => {
        const nut = event.target.closest("[data-bo-khach]");
        if (!nut || danhSach.rows.length <= 1) return;
        nut.closest("tr").remove();
        coThayDoi = true;
        capNhatDanhSach();
        them.focus();
    });
    form.addEventListener("input", () => { coThayDoi = true; });
    form.addEventListener("submit", (event) => {
        if (dangLuu) {
            event.preventDefault();
            return;
        }
        dangLuu = true;
        form.querySelector("[data-luu-phieu]").disabled = true;
    });
    form.querySelector("[data-dong-phieu]").addEventListener("click", (event) => {
        if (coThayDoi && !window.confirm("Đóng màn hình và bỏ các thay đổi chưa lưu?")) event.preventDefault();
    });
    form.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && !event.defaultPrevented && event.target.tagName !== "SELECT") {
            event.preventDefault();
            form.querySelector("[data-dong-phieu]").click();
        }
    });
    capNhatDanhSach();
})();
