namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1727 = Foo of Foo1726 | Bar

[<RequireQualifiedAccess>]
module Foo1727 =
    let foo: Foo1727 = Foo1727.Foo Foo1726.foo
