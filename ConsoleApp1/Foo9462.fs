namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9462 = Foo of Foo9461 | Bar

[<RequireQualifiedAccess>]
module Foo9462 =
    let foo: Foo9462 = Foo9462.Foo Foo9461.foo
