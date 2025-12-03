namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5243 = Foo of Foo5242 | Bar

[<RequireQualifiedAccess>]
module Foo5243 =
    let foo: Foo5243 = Foo5243.Foo Foo5242.foo
