namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9495 = Foo of Foo9494 | Bar

[<RequireQualifiedAccess>]
module Foo9495 =
    let foo: Foo9495 = Foo9495.Foo Foo9494.foo
