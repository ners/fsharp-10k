namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2186 = Foo of Foo2185 | Bar

[<RequireQualifiedAccess>]
module Foo2186 =
    let foo: Foo2186 = Foo2186.Foo Foo2185.foo
