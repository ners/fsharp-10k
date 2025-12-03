namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3549 = Foo of Foo3548 | Bar

[<RequireQualifiedAccess>]
module Foo3549 =
    let foo: Foo3549 = Foo3549.Foo Foo3548.foo
