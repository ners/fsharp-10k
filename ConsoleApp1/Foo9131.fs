namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9131 = Foo of Foo9130 | Bar

[<RequireQualifiedAccess>]
module Foo9131 =
    let foo: Foo9131 = Foo9131.Foo Foo9130.foo
