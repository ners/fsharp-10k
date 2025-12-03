namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9558 = Foo of Foo9557 | Bar

[<RequireQualifiedAccess>]
module Foo9558 =
    let foo: Foo9558 = Foo9558.Foo Foo9557.foo
