namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6114 = Foo of Foo6113 | Bar

[<RequireQualifiedAccess>]
module Foo6114 =
    let foo: Foo6114 = Foo6114.Foo Foo6113.foo
