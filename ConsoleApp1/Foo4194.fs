namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4194 = Foo of Foo4193 | Bar

[<RequireQualifiedAccess>]
module Foo4194 =
    let foo: Foo4194 = Foo4194.Foo Foo4193.foo
