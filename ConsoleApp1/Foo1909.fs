namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1909 = Foo of Foo1908 | Bar

[<RequireQualifiedAccess>]
module Foo1909 =
    let foo: Foo1909 = Foo1909.Foo Foo1908.foo
