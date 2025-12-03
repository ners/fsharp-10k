namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3546 = Foo of Foo3545 | Bar

[<RequireQualifiedAccess>]
module Foo3546 =
    let foo: Foo3546 = Foo3546.Foo Foo3545.foo
