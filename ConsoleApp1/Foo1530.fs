namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1530 = Foo of Foo1529 | Bar

[<RequireQualifiedAccess>]
module Foo1530 =
    let foo: Foo1530 = Foo1530.Foo Foo1529.foo
