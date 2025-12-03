namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9271 = Foo of Foo9270 | Bar

[<RequireQualifiedAccess>]
module Foo9271 =
    let foo: Foo9271 = Foo9271.Foo Foo9270.foo
