namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2268 = Foo of Foo2267 | Bar

[<RequireQualifiedAccess>]
module Foo2268 =
    let foo: Foo2268 = Foo2268.Foo Foo2267.foo
