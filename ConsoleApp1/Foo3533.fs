namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3533 = Foo of Foo3532 | Bar

[<RequireQualifiedAccess>]
module Foo3533 =
    let foo: Foo3533 = Foo3533.Foo Foo3532.foo
