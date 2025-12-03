namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9312 = Foo of Foo9311 | Bar

[<RequireQualifiedAccess>]
module Foo9312 =
    let foo: Foo9312 = Foo9312.Foo Foo9311.foo
