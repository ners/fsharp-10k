namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3544 = Foo of Foo3543 | Bar

[<RequireQualifiedAccess>]
module Foo3544 =
    let foo: Foo3544 = Foo3544.Foo Foo3543.foo
