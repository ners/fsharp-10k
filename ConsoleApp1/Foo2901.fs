namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2901 = Foo of Foo2900 | Bar

[<RequireQualifiedAccess>]
module Foo2901 =
    let foo: Foo2901 = Foo2901.Foo Foo2900.foo
