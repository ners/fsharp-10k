namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4152 = Foo of Foo4151 | Bar

[<RequireQualifiedAccess>]
module Foo4152 =
    let foo: Foo4152 = Foo4152.Foo Foo4151.foo
