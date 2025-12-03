namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6339 = Foo of Foo6338 | Bar

[<RequireQualifiedAccess>]
module Foo6339 =
    let foo: Foo6339 = Foo6339.Foo Foo6338.foo
