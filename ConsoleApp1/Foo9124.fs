namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9124 = Foo of Foo9123 | Bar

[<RequireQualifiedAccess>]
module Foo9124 =
    let foo: Foo9124 = Foo9124.Foo Foo9123.foo
