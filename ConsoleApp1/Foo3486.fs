namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3486 = Foo of Foo3485 | Bar

[<RequireQualifiedAccess>]
module Foo3486 =
    let foo: Foo3486 = Foo3486.Foo Foo3485.foo
