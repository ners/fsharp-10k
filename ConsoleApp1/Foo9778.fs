namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9778 = Foo of Foo9777 | Bar

[<RequireQualifiedAccess>]
module Foo9778 =
    let foo: Foo9778 = Foo9778.Foo Foo9777.foo
