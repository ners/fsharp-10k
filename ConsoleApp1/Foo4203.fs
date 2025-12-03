namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4203 = Foo of Foo4202 | Bar

[<RequireQualifiedAccess>]
module Foo4203 =
    let foo: Foo4203 = Foo4203.Foo Foo4202.foo
