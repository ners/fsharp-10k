namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6942 = Foo of Foo6941 | Bar

[<RequireQualifiedAccess>]
module Foo6942 =
    let foo: Foo6942 = Foo6942.Foo Foo6941.foo
