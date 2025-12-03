namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1750 = Foo of Foo1749 | Bar

[<RequireQualifiedAccess>]
module Foo1750 =
    let foo: Foo1750 = Foo1750.Foo Foo1749.foo
