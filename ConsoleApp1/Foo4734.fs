namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4734 = Foo of Foo4733 | Bar

[<RequireQualifiedAccess>]
module Foo4734 =
    let foo: Foo4734 = Foo4734.Foo Foo4733.foo
