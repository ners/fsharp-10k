namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1517 = Foo of Foo1516 | Bar

[<RequireQualifiedAccess>]
module Foo1517 =
    let foo: Foo1517 = Foo1517.Foo Foo1516.foo
