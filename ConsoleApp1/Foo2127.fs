namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2127 = Foo of Foo2126 | Bar

[<RequireQualifiedAccess>]
module Foo2127 =
    let foo: Foo2127 = Foo2127.Foo Foo2126.foo
