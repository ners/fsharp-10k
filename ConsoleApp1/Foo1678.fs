namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1678 = Foo of Foo1677 | Bar

[<RequireQualifiedAccess>]
module Foo1678 =
    let foo: Foo1678 = Foo1678.Foo Foo1677.foo
