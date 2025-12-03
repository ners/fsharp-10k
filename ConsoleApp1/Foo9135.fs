namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9135 = Foo of Foo9134 | Bar

[<RequireQualifiedAccess>]
module Foo9135 =
    let foo: Foo9135 = Foo9135.Foo Foo9134.foo
