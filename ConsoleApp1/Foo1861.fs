namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1861 = Foo of Foo1860 | Bar

[<RequireQualifiedAccess>]
module Foo1861 =
    let foo: Foo1861 = Foo1861.Foo Foo1860.foo
