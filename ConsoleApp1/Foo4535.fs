namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4535 = Foo of Foo4534 | Bar

[<RequireQualifiedAccess>]
module Foo4535 =
    let foo: Foo4535 = Foo4535.Foo Foo4534.foo
