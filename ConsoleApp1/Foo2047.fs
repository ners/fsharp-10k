namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2047 = Foo of Foo2046 | Bar

[<RequireQualifiedAccess>]
module Foo2047 =
    let foo: Foo2047 = Foo2047.Foo Foo2046.foo
