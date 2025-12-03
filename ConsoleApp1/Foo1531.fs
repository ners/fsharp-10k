namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1531 = Foo of Foo1530 | Bar

[<RequireQualifiedAccess>]
module Foo1531 =
    let foo: Foo1531 = Foo1531.Foo Foo1530.foo
