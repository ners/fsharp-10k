namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3519 = Foo of Foo3518 | Bar

[<RequireQualifiedAccess>]
module Foo3519 =
    let foo: Foo3519 = Foo3519.Foo Foo3518.foo
