namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo662 = Foo of Foo661 | Bar

[<RequireQualifiedAccess>]
module Foo662 =
    let foo: Foo662 = Foo662.Foo Foo661.foo
