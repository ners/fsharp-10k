namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1743 = Foo of Foo1742 | Bar

[<RequireQualifiedAccess>]
module Foo1743 =
    let foo: Foo1743 = Foo1743.Foo Foo1742.foo
