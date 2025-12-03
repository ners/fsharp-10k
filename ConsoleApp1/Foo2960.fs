namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2960 = Foo of Foo2959 | Bar

[<RequireQualifiedAccess>]
module Foo2960 =
    let foo: Foo2960 = Foo2960.Foo Foo2959.foo
