namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1694 = Foo of Foo1693 | Bar

[<RequireQualifiedAccess>]
module Foo1694 =
    let foo: Foo1694 = Foo1694.Foo Foo1693.foo
