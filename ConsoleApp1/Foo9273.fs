namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9273 = Foo of Foo9272 | Bar

[<RequireQualifiedAccess>]
module Foo9273 =
    let foo: Foo9273 = Foo9273.Foo Foo9272.foo
