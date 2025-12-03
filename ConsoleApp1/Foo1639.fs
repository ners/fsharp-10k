namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1639 = Foo of Foo1638 | Bar

[<RequireQualifiedAccess>]
module Foo1639 =
    let foo: Foo1639 = Foo1639.Foo Foo1638.foo
