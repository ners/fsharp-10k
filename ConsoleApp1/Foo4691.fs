namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4691 = Foo of Foo4690 | Bar

[<RequireQualifiedAccess>]
module Foo4691 =
    let foo: Foo4691 = Foo4691.Foo Foo4690.foo
