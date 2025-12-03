namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3580 = Foo of Foo3579 | Bar

[<RequireQualifiedAccess>]
module Foo3580 =
    let foo: Foo3580 = Foo3580.Foo Foo3579.foo
