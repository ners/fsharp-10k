namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2624 = Foo of Foo2623 | Bar

[<RequireQualifiedAccess>]
module Foo2624 =
    let foo: Foo2624 = Foo2624.Foo Foo2623.foo
