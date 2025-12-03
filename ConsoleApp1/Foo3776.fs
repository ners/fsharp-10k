namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3776 = Foo of Foo3775 | Bar

[<RequireQualifiedAccess>]
module Foo3776 =
    let foo: Foo3776 = Foo3776.Foo Foo3775.foo
