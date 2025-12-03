namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3560 = Foo of Foo3559 | Bar

[<RequireQualifiedAccess>]
module Foo3560 =
    let foo: Foo3560 = Foo3560.Foo Foo3559.foo
