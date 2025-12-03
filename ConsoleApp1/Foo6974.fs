namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6974 = Foo of Foo6973 | Bar

[<RequireQualifiedAccess>]
module Foo6974 =
    let foo: Foo6974 = Foo6974.Foo Foo6973.foo
