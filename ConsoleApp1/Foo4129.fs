namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4129 = Foo of Foo4128 | Bar

[<RequireQualifiedAccess>]
module Foo4129 =
    let foo: Foo4129 = Foo4129.Foo Foo4128.foo
