namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4269 = Foo of Foo4268 | Bar

[<RequireQualifiedAccess>]
module Foo4269 =
    let foo: Foo4269 = Foo4269.Foo Foo4268.foo
