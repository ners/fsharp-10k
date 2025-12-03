namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1807 = Foo of Foo1806 | Bar

[<RequireQualifiedAccess>]
module Foo1807 =
    let foo: Foo1807 = Foo1807.Foo Foo1806.foo
