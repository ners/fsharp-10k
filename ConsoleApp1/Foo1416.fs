namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1416 = Foo of Foo1415 | Bar

[<RequireQualifiedAccess>]
module Foo1416 =
    let foo: Foo1416 = Foo1416.Foo Foo1415.foo
