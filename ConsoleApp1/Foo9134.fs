namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9134 = Foo of Foo9133 | Bar

[<RequireQualifiedAccess>]
module Foo9134 =
    let foo: Foo9134 = Foo9134.Foo Foo9133.foo
