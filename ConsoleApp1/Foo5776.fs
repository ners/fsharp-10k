namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5776 = Foo of Foo5775 | Bar

[<RequireQualifiedAccess>]
module Foo5776 =
    let foo: Foo5776 = Foo5776.Foo Foo5775.foo
