namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6976 = Foo of Foo6975 | Bar

[<RequireQualifiedAccess>]
module Foo6976 =
    let foo: Foo6976 = Foo6976.Foo Foo6975.foo
