namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1751 = Foo of Foo1750 | Bar

[<RequireQualifiedAccess>]
module Foo1751 =
    let foo: Foo1751 = Foo1751.Foo Foo1750.foo
