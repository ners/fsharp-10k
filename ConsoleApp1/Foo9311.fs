namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9311 = Foo of Foo9310 | Bar

[<RequireQualifiedAccess>]
module Foo9311 =
    let foo: Foo9311 = Foo9311.Foo Foo9310.foo
