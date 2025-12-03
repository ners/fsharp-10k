namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3416 = Foo of Foo3415 | Bar

[<RequireQualifiedAccess>]
module Foo3416 =
    let foo: Foo3416 = Foo3416.Foo Foo3415.foo
