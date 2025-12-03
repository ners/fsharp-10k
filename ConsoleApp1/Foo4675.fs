namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4675 = Foo of Foo4674 | Bar

[<RequireQualifiedAccess>]
module Foo4675 =
    let foo: Foo4675 = Foo4675.Foo Foo4674.foo
