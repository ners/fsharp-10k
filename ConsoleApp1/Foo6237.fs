namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6237 = Foo of Foo6236 | Bar

[<RequireQualifiedAccess>]
module Foo6237 =
    let foo: Foo6237 = Foo6237.Foo Foo6236.foo
