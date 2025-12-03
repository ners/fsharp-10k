namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2060 = Foo of Foo2059 | Bar

[<RequireQualifiedAccess>]
module Foo2060 =
    let foo: Foo2060 = Foo2060.Foo Foo2059.foo
