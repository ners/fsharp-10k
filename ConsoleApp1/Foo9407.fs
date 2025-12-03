namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9407 = Foo of Foo9406 | Bar

[<RequireQualifiedAccess>]
module Foo9407 =
    let foo: Foo9407 = Foo9407.Foo Foo9406.foo
