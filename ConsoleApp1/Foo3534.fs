namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3534 = Foo of Foo3533 | Bar

[<RequireQualifiedAccess>]
module Foo3534 =
    let foo: Foo3534 = Foo3534.Foo Foo3533.foo
