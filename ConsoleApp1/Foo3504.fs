namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3504 = Foo of Foo3503 | Bar

[<RequireQualifiedAccess>]
module Foo3504 =
    let foo: Foo3504 = Foo3504.Foo Foo3503.foo
