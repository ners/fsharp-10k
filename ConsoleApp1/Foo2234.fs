namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2234 = Foo of Foo2233 | Bar

[<RequireQualifiedAccess>]
module Foo2234 =
    let foo: Foo2234 = Foo2234.Foo Foo2233.foo
