namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo266 = Foo of Foo265 | Bar

[<RequireQualifiedAccess>]
module Foo266 =
    let foo: Foo266 = Foo266.Foo Foo265.foo
