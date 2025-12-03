namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo463 = Foo of Foo462 | Bar

[<RequireQualifiedAccess>]
module Foo463 =
    let foo: Foo463 = Foo463.Foo Foo462.foo
