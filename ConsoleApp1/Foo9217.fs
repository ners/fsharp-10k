namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9217 = Foo of Foo9216 | Bar

[<RequireQualifiedAccess>]
module Foo9217 =
    let foo: Foo9217 = Foo9217.Foo Foo9216.foo
