namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3675 = Foo of Foo3674 | Bar

[<RequireQualifiedAccess>]
module Foo3675 =
    let foo: Foo3675 = Foo3675.Foo Foo3674.foo
