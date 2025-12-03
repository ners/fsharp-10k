namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6763 = Foo of Foo6762 | Bar

[<RequireQualifiedAccess>]
module Foo6763 =
    let foo: Foo6763 = Foo6763.Foo Foo6762.foo
