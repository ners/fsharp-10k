namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1864 = Foo of Foo1863 | Bar

[<RequireQualifiedAccess>]
module Foo1864 =
    let foo: Foo1864 = Foo1864.Foo Foo1863.foo
