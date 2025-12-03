namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6439 = Foo of Foo6438 | Bar

[<RequireQualifiedAccess>]
module Foo6439 =
    let foo: Foo6439 = Foo6439.Foo Foo6438.foo
