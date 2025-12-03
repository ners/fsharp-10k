namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4741 = Foo of Foo4740 | Bar

[<RequireQualifiedAccess>]
module Foo4741 =
    let foo: Foo4741 = Foo4741.Foo Foo4740.foo
