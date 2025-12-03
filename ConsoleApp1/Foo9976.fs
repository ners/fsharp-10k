namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9976 = Foo of Foo9975 | Bar

[<RequireQualifiedAccess>]
module Foo9976 =
    let foo: Foo9976 = Foo9976.Foo Foo9975.foo
