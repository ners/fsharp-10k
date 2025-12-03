namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6971 = Foo of Foo6970 | Bar

[<RequireQualifiedAccess>]
module Foo6971 =
    let foo: Foo6971 = Foo6971.Foo Foo6970.foo
