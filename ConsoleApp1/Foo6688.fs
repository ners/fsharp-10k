namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6688 = Foo of Foo6687 | Bar

[<RequireQualifiedAccess>]
module Foo6688 =
    let foo: Foo6688 = Foo6688.Foo Foo6687.foo
