namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1546 = Foo of Foo1545 | Bar

[<RequireQualifiedAccess>]
module Foo1546 =
    let foo: Foo1546 = Foo1546.Foo Foo1545.foo
