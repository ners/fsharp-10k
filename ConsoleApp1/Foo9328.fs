namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9328 = Foo of Foo9327 | Bar

[<RequireQualifiedAccess>]
module Foo9328 =
    let foo: Foo9328 = Foo9328.Foo Foo9327.foo
