namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2821 = Foo of Foo2820 | Bar

[<RequireQualifiedAccess>]
module Foo2821 =
    let foo: Foo2821 = Foo2821.Foo Foo2820.foo
