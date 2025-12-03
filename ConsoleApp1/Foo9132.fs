namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9132 = Foo of Foo9131 | Bar

[<RequireQualifiedAccess>]
module Foo9132 =
    let foo: Foo9132 = Foo9132.Foo Foo9131.foo
