namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2957 = Foo of Foo2956 | Bar

[<RequireQualifiedAccess>]
module Foo2957 =
    let foo: Foo2957 = Foo2957.Foo Foo2956.foo
