namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1857 = Foo of Foo1856 | Bar

[<RequireQualifiedAccess>]
module Foo1857 =
    let foo: Foo1857 = Foo1857.Foo Foo1856.foo
