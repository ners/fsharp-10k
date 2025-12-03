namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1726 = Foo of Foo1725 | Bar

[<RequireQualifiedAccess>]
module Foo1726 =
    let foo: Foo1726 = Foo1726.Foo Foo1725.foo
