namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6975 = Foo of Foo6974 | Bar

[<RequireQualifiedAccess>]
module Foo6975 =
    let foo: Foo6975 = Foo6975.Foo Foo6974.foo
