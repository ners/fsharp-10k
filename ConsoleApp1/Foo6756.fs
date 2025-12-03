namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6756 = Foo of Foo6755 | Bar

[<RequireQualifiedAccess>]
module Foo6756 =
    let foo: Foo6756 = Foo6756.Foo Foo6755.foo
