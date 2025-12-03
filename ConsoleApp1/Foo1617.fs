namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1617 = Foo of Foo1616 | Bar

[<RequireQualifiedAccess>]
module Foo1617 =
    let foo: Foo1617 = Foo1617.Foo Foo1616.foo
