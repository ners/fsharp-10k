namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4151 = Foo of Foo4150 | Bar

[<RequireQualifiedAccess>]
module Foo4151 =
    let foo: Foo4151 = Foo4151.Foo Foo4150.foo
