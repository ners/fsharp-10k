namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1823 = Foo of Foo1822 | Bar

[<RequireQualifiedAccess>]
module Foo1823 =
    let foo: Foo1823 = Foo1823.Foo Foo1822.foo
