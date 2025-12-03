namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1793 = Foo of Foo1792 | Bar

[<RequireQualifiedAccess>]
module Foo1793 =
    let foo: Foo1793 = Foo1793.Foo Foo1792.foo
