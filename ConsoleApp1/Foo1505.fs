namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1505 = Foo of Foo1504 | Bar

[<RequireQualifiedAccess>]
module Foo1505 =
    let foo: Foo1505 = Foo1505.Foo Foo1504.foo
