namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9408 = Foo of Foo9407 | Bar

[<RequireQualifiedAccess>]
module Foo9408 =
    let foo: Foo9408 = Foo9408.Foo Foo9407.foo
