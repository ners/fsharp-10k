namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2046 = Foo of Foo2045 | Bar

[<RequireQualifiedAccess>]
module Foo2046 =
    let foo: Foo2046 = Foo2046.Foo Foo2045.foo
