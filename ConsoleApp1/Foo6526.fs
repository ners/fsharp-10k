namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6526 = Foo of Foo6525 | Bar

[<RequireQualifiedAccess>]
module Foo6526 =
    let foo: Foo6526 = Foo6526.Foo Foo6525.foo
