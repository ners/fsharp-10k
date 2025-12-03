namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6115 = Foo of Foo6114 | Bar

[<RequireQualifiedAccess>]
module Foo6115 =
    let foo: Foo6115 = Foo6115.Foo Foo6114.foo
