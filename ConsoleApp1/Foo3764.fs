namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3764 = Foo of Foo3763 | Bar

[<RequireQualifiedAccess>]
module Foo3764 =
    let foo: Foo3764 = Foo3764.Foo Foo3763.foo
