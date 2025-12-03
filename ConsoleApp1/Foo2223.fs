namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2223 = Foo of Foo2222 | Bar

[<RequireQualifiedAccess>]
module Foo2223 =
    let foo: Foo2223 = Foo2223.Foo Foo2222.foo
