namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1300 = Foo of Foo1299 | Bar

[<RequireQualifiedAccess>]
module Foo1300 =
    let foo: Foo1300 = Foo1300.Foo Foo1299.foo
