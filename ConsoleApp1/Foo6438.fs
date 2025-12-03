namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6438 = Foo of Foo6437 | Bar

[<RequireQualifiedAccess>]
module Foo6438 =
    let foo: Foo6438 = Foo6438.Foo Foo6437.foo
