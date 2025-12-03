namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3532 = Foo of Foo3531 | Bar

[<RequireQualifiedAccess>]
module Foo3532 =
    let foo: Foo3532 = Foo3532.Foo Foo3531.foo
