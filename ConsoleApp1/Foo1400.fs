namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1400 = Foo of Foo1399 | Bar

[<RequireQualifiedAccess>]
module Foo1400 =
    let foo: Foo1400 = Foo1400.Foo Foo1399.foo
