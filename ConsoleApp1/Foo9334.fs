namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9334 = Foo of Foo9333 | Bar

[<RequireQualifiedAccess>]
module Foo9334 =
    let foo: Foo9334 = Foo9334.Foo Foo9333.foo
