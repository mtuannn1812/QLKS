// Sơ đồ phòng: lọc theo tình trạng, tìm theo tên phòng hoặc tên khách ngay trên trang.
(() => {
    const oTim = document.getElementById("txtTimPhong");
    if (!oTim) return;

    // Bỏ dấu và chữ hoa để gõ "tran" vẫn ra "Trần".
    const chuan = chu => chu.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/đ/g, "d")
        .replace(/\s+/g, " ").trim();
    const layChu = (o, chon) => chuan(o.querySelector(chon)?.textContent ?? "");

    const cacLoai = [...document.querySelectorAll(".loai-phong")];
    const cacPhong = [...document.querySelectorAll(".o-phong")].map(o => ({
        o,
        tinhTrang: o.classList.contains("co-khach") ? "thue" : "trong",
        phong: layChu(o, "h3"),
        khach: layChu(o, ".khach .ten-khach"),
        diCung: layChu(o, ".di-cung .ten-khach"),
        dongDiCung: o.querySelector(".di-cung")
    }));

    function loc() {
        const tinhTrang = document.querySelector("input[name=locTinhTrang]:checked").value;
        const chu = chuan(oTim.value);
        for (const p of cacPhong) {
            const khop = p.phong.includes(chu) || p.khach.includes(chu);
            const khopDiCung = !khop && p.diCung.includes(chu);
            p.o.hidden = !(khop || khopDiCung) || (tinhTrang !== "" && tinhTrang !== p.tinhTrang);
            if (p.dongDiCung) p.dongDiCung.hidden = !khopDiCung;
        }
        for (const loai of cacLoai) loai.hidden = !loai.querySelector(".o-phong:not([hidden])");
        document.getElementById("lblKhongCoPhong").hidden = cacLoai.some(loai => !loai.hidden);
    }

    oTim.addEventListener("input", loc);
    document.querySelectorAll("input[name=locTinhTrang]").forEach(nut => nut.addEventListener("change", loc));
    // Bấm Back về trang này thì trình duyệt trả lại ô tìm và nút lọc cũ, nên lọc lại cho khớp.
    window.addEventListener("pageshow", loc);
})();
