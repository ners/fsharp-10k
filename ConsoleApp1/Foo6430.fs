namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6430 = Foo of Foo6429 | Bar

[<RequireQualifiedAccess>]
module Foo6430 =
    let foo: Foo6430 = Foo6430.Foo Foo6429.foo
