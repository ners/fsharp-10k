namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6352 = Foo of Foo6351 | Bar

[<RequireQualifiedAccess>]
module Foo6352 =
    let foo: Foo6352 = Foo6352.Foo Foo6351.foo
