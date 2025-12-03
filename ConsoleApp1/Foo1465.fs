namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1465 = Foo of Foo1464 | Bar

[<RequireQualifiedAccess>]
module Foo1465 =
    let foo: Foo1465 = Foo1465.Foo Foo1464.foo
