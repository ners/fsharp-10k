namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9264 = Foo of Foo9263 | Bar

[<RequireQualifiedAccess>]
module Foo9264 =
    let foo: Foo9264 = Foo9264.Foo Foo9263.foo
