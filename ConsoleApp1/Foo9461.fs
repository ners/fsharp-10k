namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9461 = Foo of Foo9460 | Bar

[<RequireQualifiedAccess>]
module Foo9461 =
    let foo: Foo9461 = Foo9461.Foo Foo9460.foo
