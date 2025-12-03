namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5777 = Foo of Foo5776 | Bar

[<RequireQualifiedAccess>]
module Foo5777 =
    let foo: Foo5777 = Foo5777.Foo Foo5776.foo
