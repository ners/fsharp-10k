namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6095 = Foo of Foo6094 | Bar

[<RequireQualifiedAccess>]
module Foo6095 =
    let foo: Foo6095 = Foo6095.Foo Foo6094.foo
