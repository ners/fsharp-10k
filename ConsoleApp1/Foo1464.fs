namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1464 = Foo of Foo1463 | Bar

[<RequireQualifiedAccess>]
module Foo1464 =
    let foo: Foo1464 = Foo1464.Foo Foo1463.foo
