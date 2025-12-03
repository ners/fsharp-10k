namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3451 = Foo of Foo3450 | Bar

[<RequireQualifiedAccess>]
module Foo3451 =
    let foo: Foo3451 = Foo3451.Foo Foo3450.foo
