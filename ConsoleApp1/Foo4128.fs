namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4128 = Foo of Foo4127 | Bar

[<RequireQualifiedAccess>]
module Foo4128 =
    let foo: Foo4128 = Foo4128.Foo Foo4127.foo
