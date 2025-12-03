namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2184 = Foo of Foo2183 | Bar

[<RequireQualifiedAccess>]
module Foo2184 =
    let foo: Foo2184 = Foo2184.Foo Foo2183.foo
