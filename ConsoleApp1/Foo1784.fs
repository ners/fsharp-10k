namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1784 = Foo of Foo1783 | Bar

[<RequireQualifiedAccess>]
module Foo1784 =
    let foo: Foo1784 = Foo1784.Foo Foo1783.foo
