namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4777 = Foo of Foo4776 | Bar

[<RequireQualifiedAccess>]
module Foo4777 =
    let foo: Foo4777 = Foo4777.Foo Foo4776.foo
