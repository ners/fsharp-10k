namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1576 = Foo of Foo1575 | Bar

[<RequireQualifiedAccess>]
module Foo1576 =
    let foo: Foo1576 = Foo1576.Foo Foo1575.foo
