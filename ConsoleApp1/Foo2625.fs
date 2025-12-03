namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2625 = Foo of Foo2624 | Bar

[<RequireQualifiedAccess>]
module Foo2625 =
    let foo: Foo2625 = Foo2625.Foo Foo2624.foo
