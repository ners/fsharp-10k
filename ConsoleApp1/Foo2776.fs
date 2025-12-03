namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2776 = Foo of Foo2775 | Bar

[<RequireQualifiedAccess>]
module Foo2776 =
    let foo: Foo2776 = Foo2776.Foo Foo2775.foo
