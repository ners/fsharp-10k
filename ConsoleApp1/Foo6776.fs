namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6776 = Foo of Foo6775 | Bar

[<RequireQualifiedAccess>]
module Foo6776 =
    let foo: Foo6776 = Foo6776.Foo Foo6775.foo
