namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4574 = Foo of Foo4573 | Bar

[<RequireQualifiedAccess>]
module Foo4574 =
    let foo: Foo4574 = Foo4574.Foo Foo4573.foo
