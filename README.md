Kütüphane ve Medya Kataloğu

Proje Hakkında

Bu proje, C# programlama dili kullanılarak geliştirilmiş konsol tabanlı bir Kütüphane ve Medya Kataloğu uygulamasıdır. Uygulama üzerinden üyeler ve materyaller yönetilebilir, ödünç verme ve iade işlemleri gerçekleştirilebilir.

Kullanılan Teknolojiler

C#

.NET 8

Nesne Yönelimli Programlama (OOP)

Proje Özellikleri

Üye ekleme

Kitap, dergi ve DVD ekleme

Materyalleri listeleme

Üye ve materyal arama

Ödünç verme ve iade işlemleri

Gecikme süresi ve ceza hesaplama

Gecikmiş materyalleri raporlama

Hatalı işlemleri özel exception sınıfıyla kontrol etme

Proje Yapısı

Modeller: Üye, materyal, kitap, dergi ve DVD sınıfları

Arayuzler: IAranabilir arayüzü

Hatalar: GecersizIslemException sınıfı

Program.cs: Konsol menüsü ve kullanıcı etkileşimi

Kutuphane.cs: Üye, materyal, ödünç ve iade işlemlerinin yönetimi

Projenin Çalıştırılması

Projeyi GitHub üzerinden bilgisayarınıza klonlayın.

Proje klasörünü Visual Studio veya Visual Studio Code ile açın.

Terminali açarak aşağıdaki komutu çalıştırın:

cd KutuphaneVeMedya
dotnet run

Proje çalıştığında ana menü ekrana gelir. Menü üzerinden üye ve materyal ekleme, listeleme, arama, ödünç verme, iade alma ve gecikme raporu işlemleri gerçekleştirilebilir.