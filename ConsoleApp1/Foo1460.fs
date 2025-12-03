namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1460 = Foo of Foo1459 | Bar

[<RequireQualifiedAccess>]
module Foo1460 =
    let foo: Foo1460 = Foo1460.Foo Foo1459.foo
