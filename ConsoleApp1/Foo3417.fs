namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3417 = Foo of Foo3416 | Bar

[<RequireQualifiedAccess>]
module Foo3417 =
    let foo: Foo3417 = Foo3417.Foo Foo3416.foo
