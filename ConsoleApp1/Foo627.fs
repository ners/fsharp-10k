namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo627 = Foo of Foo626 | Bar

[<RequireQualifiedAccess>]
module Foo627 =
    let foo: Foo627 = Foo627.Foo Foo626.foo
