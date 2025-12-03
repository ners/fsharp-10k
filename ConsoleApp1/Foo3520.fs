namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3520 = Foo of Foo3519 | Bar

[<RequireQualifiedAccess>]
module Foo3520 =
    let foo: Foo3520 = Foo3520.Foo Foo3519.foo
