namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4150 = Foo of Foo4149 | Bar

[<RequireQualifiedAccess>]
module Foo4150 =
    let foo: Foo4150 = Foo4150.Foo Foo4149.foo
