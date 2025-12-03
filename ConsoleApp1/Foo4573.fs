namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4573 = Foo of Foo4572 | Bar

[<RequireQualifiedAccess>]
module Foo4573 =
    let foo: Foo4573 = Foo4573.Foo Foo4572.foo
