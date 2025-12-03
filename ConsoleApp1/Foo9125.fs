namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9125 = Foo of Foo9124 | Bar

[<RequireQualifiedAccess>]
module Foo9125 =
    let foo: Foo9125 = Foo9125.Foo Foo9124.foo
