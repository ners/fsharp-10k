namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3415 = Foo of Foo3414 | Bar

[<RequireQualifiedAccess>]
module Foo3415 =
    let foo: Foo3415 = Foo3415.Foo Foo3414.foo
