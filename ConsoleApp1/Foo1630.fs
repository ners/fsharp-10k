namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1630 = Foo of Foo1629 | Bar

[<RequireQualifiedAccess>]
module Foo1630 =
    let foo: Foo1630 = Foo1630.Foo Foo1629.foo
