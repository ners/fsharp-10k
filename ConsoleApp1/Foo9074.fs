namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9074 = Foo of Foo9073 | Bar

[<RequireQualifiedAccess>]
module Foo9074 =
    let foo: Foo9074 = Foo9074.Foo Foo9073.foo
