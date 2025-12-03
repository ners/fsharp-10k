namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3511 = Foo of Foo3510 | Bar

[<RequireQualifiedAccess>]
module Foo3511 =
    let foo: Foo3511 = Foo3511.Foo Foo3510.foo
