namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2159 = Foo of Foo2158 | Bar

[<RequireQualifiedAccess>]
module Foo2159 =
    let foo: Foo2159 = Foo2159.Foo Foo2158.foo
