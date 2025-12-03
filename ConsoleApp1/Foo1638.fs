namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1638 = Foo of Foo1637 | Bar

[<RequireQualifiedAccess>]
module Foo1638 =
    let foo: Foo1638 = Foo1638.Foo Foo1637.foo
