namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9671 = Foo of Foo9670 | Bar

[<RequireQualifiedAccess>]
module Foo9671 =
    let foo: Foo9671 = Foo9671.Foo Foo9670.foo
