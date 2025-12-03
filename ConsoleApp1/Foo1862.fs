namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1862 = Foo of Foo1861 | Bar

[<RequireQualifiedAccess>]
module Foo1862 =
    let foo: Foo1862 = Foo1862.Foo Foo1861.foo
