namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2061 = Foo of Foo2060 | Bar

[<RequireQualifiedAccess>]
module Foo2061 =
    let foo: Foo2061 = Foo2061.Foo Foo2060.foo
