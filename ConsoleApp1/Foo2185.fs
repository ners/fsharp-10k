namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2185 = Foo of Foo2184 | Bar

[<RequireQualifiedAccess>]
module Foo2185 =
    let foo: Foo2185 = Foo2185.Foo Foo2184.foo
