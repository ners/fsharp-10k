namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4147 = Foo of Foo4146 | Bar

[<RequireQualifiedAccess>]
module Foo4147 =
    let foo: Foo4147 = Foo4147.Foo Foo4146.foo
