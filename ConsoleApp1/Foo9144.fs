namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9144 = Foo of Foo9143 | Bar

[<RequireQualifiedAccess>]
module Foo9144 =
    let foo: Foo9144 = Foo9144.Foo Foo9143.foo
