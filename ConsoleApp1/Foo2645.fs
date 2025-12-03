namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2645 = Foo of Foo2644 | Bar

[<RequireQualifiedAccess>]
module Foo2645 =
    let foo: Foo2645 = Foo2645.Foo Foo2644.foo
