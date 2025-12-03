namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3563 = Foo of Foo3562 | Bar

[<RequireQualifiedAccess>]
module Foo3563 =
    let foo: Foo3563 = Foo3563.Foo Foo3562.foo
