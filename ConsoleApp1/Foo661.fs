namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo661 = Foo of Foo660 | Bar

[<RequireQualifiedAccess>]
module Foo661 =
    let foo: Foo661 = Foo661.Foo Foo660.foo
