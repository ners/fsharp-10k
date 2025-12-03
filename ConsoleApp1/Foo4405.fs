namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4405 = Foo of Foo4404 | Bar

[<RequireQualifiedAccess>]
module Foo4405 =
    let foo: Foo4405 = Foo4405.Foo Foo4404.foo
