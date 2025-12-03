namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2231 = Foo of Foo2230 | Bar

[<RequireQualifiedAccess>]
module Foo2231 =
    let foo: Foo2231 = Foo2231.Foo Foo2230.foo
