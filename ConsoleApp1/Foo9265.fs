namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9265 = Foo of Foo9264 | Bar

[<RequireQualifiedAccess>]
module Foo9265 =
    let foo: Foo9265 = Foo9265.Foo Foo9264.foo
