namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4240 = Foo of Foo4239 | Bar

[<RequireQualifiedAccess>]
module Foo4240 =
    let foo: Foo4240 = Foo4240.Foo Foo4239.foo
