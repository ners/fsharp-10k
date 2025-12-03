namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9456 = Foo of Foo9455 | Bar

[<RequireQualifiedAccess>]
module Foo9456 =
    let foo: Foo9456 = Foo9456.Foo Foo9455.foo
