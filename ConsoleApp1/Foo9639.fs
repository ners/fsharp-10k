namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9639 = Foo of Foo9638 | Bar

[<RequireQualifiedAccess>]
module Foo9639 =
    let foo: Foo9639 = Foo9639.Foo Foo9638.foo
