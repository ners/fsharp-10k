namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2139 = Foo of Foo2138 | Bar

[<RequireQualifiedAccess>]
module Foo2139 =
    let foo: Foo2139 = Foo2139.Foo Foo2138.foo
