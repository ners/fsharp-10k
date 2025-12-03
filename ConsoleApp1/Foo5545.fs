namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5545 = Foo of Foo5544 | Bar

[<RequireQualifiedAccess>]
module Foo5545 =
    let foo: Foo5545 = Foo5545.Foo Foo5544.foo
