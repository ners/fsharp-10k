namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3471 = Foo of Foo3470 | Bar

[<RequireQualifiedAccess>]
module Foo3471 =
    let foo: Foo3471 = Foo3471.Foo Foo3470.foo
