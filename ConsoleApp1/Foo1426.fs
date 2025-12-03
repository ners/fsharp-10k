namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1426 = Foo of Foo1425 | Bar

[<RequireQualifiedAccess>]
module Foo1426 =
    let foo: Foo1426 = Foo1426.Foo Foo1425.foo
