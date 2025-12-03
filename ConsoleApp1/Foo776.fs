namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo776 = Foo of Foo775 | Bar

[<RequireQualifiedAccess>]
module Foo776 =
    let foo: Foo776 = Foo776.Foo Foo775.foo
