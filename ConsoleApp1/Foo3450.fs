namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3450 = Foo of Foo3449 | Bar

[<RequireQualifiedAccess>]
module Foo3450 =
    let foo: Foo3450 = Foo3450.Foo Foo3449.foo
