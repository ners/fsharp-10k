namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4965 = Foo of Foo4964 | Bar

[<RequireQualifiedAccess>]
module Foo4965 =
    let foo: Foo4965 = Foo4965.Foo Foo4964.foo
