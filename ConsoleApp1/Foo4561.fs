namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4561 = Foo of Foo4560 | Bar

[<RequireQualifiedAccess>]
module Foo4561 =
    let foo: Foo4561 = Foo4561.Foo Foo4560.foo
