(() => {
    const hopLoi = document.createElement("div");
    hopLoi.id = "loi-nhap-noi";
    hopLoi.className = "position-fixed bg-white border rounded-3 shadow px-3 py-2 small text-danger pe-none";
    hopLoi.style.zIndex = "1080";
    hopLoi.setAttribute("role", "status");
    hopLoi.hidden = true;
    document.body.append(hopLoi);

    let oDangBao = null;

    function anLoi(oNhap) {
        if (oNhap !== oDangBao) return;
        hopLoi.hidden = true;
        oDangBao = null;
    }

    function datViTriLoi() {
        if (!oDangBao) return;
        const o = oDangBao.getBoundingClientRect();
        const le = 8;
        const rong = document.documentElement.clientWidth;
        const cao = window.innerHeight;
        if (!oDangBao.isConnected || o.bottom <= 0 || o.top >= cao || o.right <= 0 || o.left >= rong) {
            anLoi(oDangBao);
            return;
        }

        hopLoi.style.maxWidth = `${Math.min(300, rong - le * 2)}px`;
        const trai = Math.max(le, Math.min(o.left, rong - hopLoi.offsetWidth - le));
        const duoi = o.bottom + 6;
        const tren = duoi + hopLoi.offsetHeight <= cao - le
            ? duoi : Math.max(le, o.top - hopLoi.offsetHeight - 6);
        hopLoi.style.left = `${trai}px`;
        hopLoi.style.top = `${tren}px`;
    }

    function hienLoi(oNhap, thongBao) {
        oDangBao = oNhap;
        hopLoi.hidden = false;
        hopLoi.textContent = thongBao;
        datViTriLoi();
    }

    window.addEventListener("resize", datViTriLoi);
    window.addEventListener("scroll", datViTriLoi, true);

    function ganKiemTra(oNhap, thongBao, kyTuSai, kiemTraGiaTri) {
        function kiemTra(hienThongBao) {
            const sai = kyTuSai?.test(oNhap.value) || kiemTraGiaTri?.(oNhap.value);
            oNhap.setCustomValidity(sai ? thongBao : "");
            if (hienThongBao && sai) hienLoi(oNhap, thongBao);
            else anLoi(oNhap);
        }

        function chanNhap(event, noiDung) {
            if (!noiDung || !kyTuSai?.test(noiDung)) return;
            event.preventDefault();
            hienLoi(oNhap, thongBao);
        }

        oNhap.addEventListener("beforeinput", event => {
            if (!event.isComposing && event.cancelable) chanNhap(event, event.data);
        });
        oNhap.addEventListener("paste", event => {
            chanNhap(event, event.clipboardData?.getData("text"));
        });
        oNhap.addEventListener("input", () => kiemTra(true));
        oNhap.addEventListener("blur", () => anLoi(oNhap));
        oNhap.addEventListener("keydown", event => {
            if (event.key !== "Escape" || oDangBao !== oNhap) return;
            event.preventDefault();
            anLoi(oNhap);
        });
        oNhap.addEventListener("invalid", event => {
            event.preventDefault();
            if (oNhap.form?.querySelector(":invalid") !== oNhap) return;
            oNhap.focus();
            hienLoi(oNhap, oNhap.validity.valueMissing ? "Vui lòng nhập thông tin này." : thongBao);
        });
        kiemTra(false);
    }

    function ngayKhongTonTai(giaTri) {
        const phan = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(giaTri);
        if (!phan) return false;
        const ngay = Number(phan[1]);
        const thang = Number(phan[2]);
        const nam = Number(phan[3]);
        const moc = new Date(0);
        moc.setUTCFullYear(nam, thang - 1, ngay);
        return nam < 1 || moc.getUTCFullYear() !== nam || moc.getUTCMonth() !== thang - 1 || moc.getUTCDate() !== ngay;
    }

    const soPhieu = document.getElementById("SoPhieu");
    if (soPhieu) {
        ganKiemTra(soPhieu, "Nhập chữ số, có thể thêm PT ở đầu, ví dụ PT000001.", /[^0-9pPtT]/,
            giaTri => !/^(?:[Pp](?:[Tt][0-9]*)?|[0-9]*)$/.test(giaTri));
    }

    for (const nhom of document.querySelectorAll("[data-nhap-ngay]")) {
        const vanBan = nhom.querySelector("[data-ngay-van-ban]");
        ganKiemTra(vanBan, "Nhập ngày hợp lệ theo định dạng dd/MM/yyyy.", /[^0-9\/]/, ngayKhongTonTai);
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
            if (!daGanLocCmnd.has(cmnd)) {
                ganKiemTra(cmnd, "CMND chỉ được nhập từ 1 đến 20 chữ số (0–9).", /[^0-9]/);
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
