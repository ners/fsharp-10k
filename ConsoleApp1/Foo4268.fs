namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4268 = Foo of Foo4267 | Bar

[<RequireQualifiedAccess>]
module Foo4268 =
    let foo: Foo4268 = Foo4268.Foo Foo4267.foo
