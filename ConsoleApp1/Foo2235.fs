namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2235 = Foo of Foo2234 | Bar

[<RequireQualifiedAccess>]
module Foo2235 =
    let foo: Foo2235 = Foo2235.Foo Foo2234.foo
