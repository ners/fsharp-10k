namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3487 = Foo of Foo3486 | Bar

[<RequireQualifiedAccess>]
module Foo3487 =
    let foo: Foo3487 = Foo3487.Foo Foo3486.foo
