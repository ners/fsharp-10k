namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo108 = Foo of Foo107 | Bar

[<RequireQualifiedAccess>]
module Foo108 =
    let foo: Foo108 = Foo108.Foo Foo107.foo
