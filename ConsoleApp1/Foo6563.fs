namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6563 = Foo of Foo6562 | Bar

[<RequireQualifiedAccess>]
module Foo6563 =
    let foo: Foo6563 = Foo6563.Foo Foo6562.foo
