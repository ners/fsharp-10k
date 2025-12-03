namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3049 = Foo of Foo3048 | Bar

[<RequireQualifiedAccess>]
module Foo3049 =
    let foo: Foo3049 = Foo3049.Foo Foo3048.foo
