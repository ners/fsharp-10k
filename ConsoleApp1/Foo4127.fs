namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4127 = Foo of Foo4126 | Bar

[<RequireQualifiedAccess>]
module Foo4127 =
    let foo: Foo4127 = Foo4127.Foo Foo4126.foo
