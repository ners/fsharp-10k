namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1501 = Foo of Foo1500 | Bar

[<RequireQualifiedAccess>]
module Foo1501 =
    let foo: Foo1501 = Foo1501.Foo Foo1500.foo
