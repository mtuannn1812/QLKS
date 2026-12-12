(() => {
    function boLocKyTu(oNhap, oLoi, kyTuSai, thongBao) {
        function kiemTra() {
            const loi = kyTuSai.test(oNhap.value) ? thongBao : "";
            oNhap.setCustomValidity(loi);
            oLoi.textContent = loi;
        }

        function chanNhap(event, noiDung) {
            if (!noiDung || !kyTuSai.test(noiDung)) return;
            event.preventDefault();
            oLoi.textContent = thongBao;
        }

        oNhap.addEventListener("beforeinput", event => {
            if (!event.isComposing && event.cancelable) chanNhap(event, event.data);
        });
        oNhap.addEventListener("paste", event => {
            chanNhap(event, event.clipboardData?.getData("text"));
        });
        oNhap.addEventListener("input", kiemTra);
        kiemTra();
    }

    for (const nhom of document.querySelectorAll("[data-nhap-ngay]")) {
        const vanBan = nhom.querySelector("[data-ngay-van-ban]");
        boLocKyTu(vanBan, nhom.nextElementSibling, /[^0-9\/]/, "Nhập ngày bằng chữ số và dấu / theo định dạng dd/MM/yyyy.");
        const lich = nhom.querySelector("[data-lich-ngay]");
        const moLich = nhom.querySelector("[data-mo-lich]");
        if (typeof lich.showPicker !== "function") continue;

        moLich.classList.remove("d-none");
        moLich.addEventListener("click", () => {
            const phan = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(vanBan.value.trim());
            lich.value = phan ? `${phan[3]}-${phan[2]}-${phan[1]}` : "";
            try {
                lich.showPicker();
            } catch {
                vanBan.focus();
            }
        });
        lich.addEventListener("change", () => {
            if (!lich.value) return;
            const [nam, thang, ngay] = lich.value.split("-");
            vanBan.value = `${ngay}/${thang}/${nam}`;
            vanBan.dispatchEvent(new Event("input", { bubbles: true }));
        });
    }

    const form = document.querySelector("[data-form-khach]");
    if (!form) return;

    const danhSach = form.querySelector("[data-danh-sach-khach]");
    const them = form.querySelector("[data-them-khach]");
    const dem = form.querySelector("[data-so-khach]");
    const mau = document.getElementById("mau-khach");
    const gioiHan = Number(form.dataset.gioiHan) || Infinity;
    let coThayDoi = false;
    let dangLuu = false;
    const daGanLocCmnd = new WeakSet();

    function capNhatDanhSach() {
        Array.from(danhSach.rows).forEach((dong, i) => {
            dong.querySelector("[data-stt]").textContent = i + 1;
            for (const o of dong.querySelectorAll("[data-truong]")) {
                o.name = `Phieu.DanhSachKhach[${i}].${o.dataset.truong}`;
                o.id = `Phieu_DanhSachKhach_${i}__${o.dataset.truong}`;
            }
            const cmnd = dong.querySelector("[data-truong='CMND']");
            const loiCmnd = dong.querySelector("[data-loi-cmnd]");
            loiCmnd.id = `${cmnd.id}_loi`;
            cmnd.setAttribute("aria-describedby", `huong-dan-cmnd ${loiCmnd.id}`);
            if (!daGanLocCmnd.has(cmnd)) {
                boLocKyTu(cmnd, loiCmnd, /[^0-9]/, "CMND chỉ được nhập chữ số từ 0 đến 9.");
                daGanLocCmnd.add(cmnd);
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
