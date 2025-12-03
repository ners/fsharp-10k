namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9133 = Foo of Foo9132 | Bar

[<RequireQualifiedAccess>]
module Foo9133 =
    let foo: Foo9133 = Foo9133.Foo Foo9132.foo
