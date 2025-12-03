namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6070 = Foo of Foo6069 | Bar

[<RequireQualifiedAccess>]
module Foo6070 =
    let foo: Foo6070 = Foo6070.Foo Foo6069.foo
