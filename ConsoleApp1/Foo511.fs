namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo511 = Foo of Foo510 | Bar

[<RequireQualifiedAccess>]
module Foo511 =
    let foo: Foo511 = Foo511.Foo Foo510.foo
