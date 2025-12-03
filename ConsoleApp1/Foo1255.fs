namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1255 = Foo of Foo1254 | Bar

[<RequireQualifiedAccess>]
module Foo1255 =
    let foo: Foo1255 = Foo1255.Foo Foo1254.foo
