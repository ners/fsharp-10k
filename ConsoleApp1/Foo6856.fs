namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6856 = Foo of Foo6855 | Bar

[<RequireQualifiedAccess>]
module Foo6856 =
    let foo: Foo6856 = Foo6856.Foo Foo6855.foo
