namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3735 = Foo of Foo3734 | Bar

[<RequireQualifiedAccess>]
module Foo3735 =
    let foo: Foo3735 = Foo3735.Foo Foo3734.foo
