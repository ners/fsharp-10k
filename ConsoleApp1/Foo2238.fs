namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2238 = Foo of Foo2237 | Bar

[<RequireQualifiedAccess>]
module Foo2238 =
    let foo: Foo2238 = Foo2238.Foo Foo2237.foo
