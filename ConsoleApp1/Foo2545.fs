namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2545 = Foo of Foo2544 | Bar

[<RequireQualifiedAccess>]
module Foo2545 =
    let foo: Foo2545 = Foo2545.Foo Foo2544.foo
