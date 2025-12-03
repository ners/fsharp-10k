namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3564 = Foo of Foo3563 | Bar

[<RequireQualifiedAccess>]
module Foo3564 =
    let foo: Foo3564 = Foo3564.Foo Foo3563.foo
