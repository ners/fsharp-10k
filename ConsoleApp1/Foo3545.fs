namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3545 = Foo of Foo3544 | Bar

[<RequireQualifiedAccess>]
module Foo3545 =
    let foo: Foo3545 = Foo3545.Foo Foo3544.foo
