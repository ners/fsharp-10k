namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1822 = Foo of Foo1821 | Bar

[<RequireQualifiedAccess>]
module Foo1822 =
    let foo: Foo1822 = Foo1822.Foo Foo1821.foo
