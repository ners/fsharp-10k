namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4002 = Foo of Foo4001 | Bar

[<RequireQualifiedAccess>]
module Foo4002 =
    let foo: Foo4002 = Foo4002.Foo Foo4001.foo
