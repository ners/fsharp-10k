namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3561 = Foo of Foo3560 | Bar

[<RequireQualifiedAccess>]
module Foo3561 =
    let foo: Foo3561 = Foo3561.Foo Foo3560.foo
