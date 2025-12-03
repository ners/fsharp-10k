namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo107 = Foo of Foo106 | Bar

[<RequireQualifiedAccess>]
module Foo107 =
    let foo: Foo107 = Foo107.Foo Foo106.foo
