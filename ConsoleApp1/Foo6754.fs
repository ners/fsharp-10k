namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6754 = Foo of Foo6753 | Bar

[<RequireQualifiedAccess>]
module Foo6754 =
    let foo: Foo6754 = Foo6754.Foo Foo6753.foo
