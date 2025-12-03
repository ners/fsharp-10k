namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1856 = Foo of Foo1855 | Bar

[<RequireQualifiedAccess>]
module Foo1856 =
    let foo: Foo1856 = Foo1856.Foo Foo1855.foo
