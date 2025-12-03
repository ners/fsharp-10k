namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo777 = Foo of Foo776 | Bar

[<RequireQualifiedAccess>]
module Foo777 =
    let foo: Foo777 = Foo777.Foo Foo776.foo
