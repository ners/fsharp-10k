namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6943 = Foo of Foo6942 | Bar

[<RequireQualifiedAccess>]
module Foo6943 =
    let foo: Foo6943 = Foo6943.Foo Foo6942.foo
