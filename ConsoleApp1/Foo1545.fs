namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1545 = Foo of Foo1544 | Bar

[<RequireQualifiedAccess>]
module Foo1545 =
    let foo: Foo1545 = Foo1545.Foo Foo1544.foo
