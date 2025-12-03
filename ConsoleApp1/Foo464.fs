namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo464 = Foo of Foo463 | Bar

[<RequireQualifiedAccess>]
module Foo464 =
    let foo: Foo464 = Foo464.Foo Foo463.foo
