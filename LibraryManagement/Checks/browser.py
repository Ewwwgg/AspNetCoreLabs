"""Run after starting LibraryManagement at http://localhost:5172."""
import argparse
from pathlib import Path
from playwright.sync_api import sync_playwright, expect

parser = argparse.ArgumentParser()
parser.add_argument("--url", default="http://localhost:5172")
parser.add_argument("--chromium", default=None)
parser.add_argument("--screenshots", type=Path)
args = parser.parse_args()

with sync_playwright() as pw:
    browser = pw.chromium.launch(executable_path=args.chromium, args=["--no-sandbox"])
    page = browser.new_page(viewport={"width": 1440, "height": 1030})
    assert page.goto(args.url).ok
    expect(page.locator("html")).to_have_attribute("lang", "uk")
    expect(page.get_by_role("row").filter(has_text="Лісова пісня")).to_be_visible()
    assert page.get_by_role("row").filter(has_text="Singleton").inner_text().split() == ["Singleton", "Так", "Так"]
    assert page.get_by_role("row").filter(has_text="Scoped").inner_text().split() == ["Scoped", "Так", "Ні"]
    assert page.get_by_role("row").filter(has_text="Transient").inner_text().split() == ["Transient", "Ні", "Ні"]
    assert page.request.post(f"{args.url}/?handler=Save", form={"Input.Title": "Без токена"}).status == 400
    page.locator("#Input_Title").fill("Перевірка бібліотеки")
    page.locator("#Input_Author").fill("Тестовий автор")
    page.locator("#Input_Year").fill("2019")
    page.get_by_role("button", name="Зберегти").click()
    expect(page.get_by_role("status")).to_contain_text("Книгу додано")
    row = page.get_by_role("row").filter(has_text="Перевірка бібліотеки")
    row.get_by_role("link", name="Змінити").click()
    expect(page.locator("#Input_Title")).to_have_value("Перевірка бібліотеки")
    page.locator("#Input_Title").fill("Оновлена книжка")
    page.get_by_role("button", name="Зберегти").click()
    expect(page.get_by_role("status")).to_contain_text("Зміни збережено")
    page.locator("#Author").fill("ТЕСТОВИЙ")
    page.locator("#Year").fill("2019")
    page.get_by_role("button", name="Знайти").click()
    expect(page.locator("table").first.locator("tbody tr")).to_have_count(1)
    expect(page.get_by_role("row").filter(has_text="Оновлена книжка")).to_be_visible()
    page.get_by_role("row").filter(has_text="Оновлена книжка").get_by_role("button", name="Видалити").click()
    expect(page.get_by_role("status")).to_contain_text("Книгу видалено")
    expect(page.get_by_role("row").filter(has_text="Оновлена книжка")).to_have_count(0)
    page.get_by_role("button", name="Зберегти").click()
    expect(page.get_by_text("Вкажіть назву.")).to_be_visible()
    expect(page.get_by_text("Вкажіть автора.")).to_be_visible()
    assert page.request.get(f"{args.url}/?id=99999").status == 404
    page.goto(args.url)
    if args.screenshots:
        args.screenshots.mkdir(parents=True, exist_ok=True)
        page.screenshot(path=args.screenshots / "HW_DI.png", full_page=True)
    browser.close()
print("Chromium: seed, CRUD, combined filter, validation, 404, antiforgery and 3 DI lifetimes passed.")
