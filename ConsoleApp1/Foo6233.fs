namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6233 = Foo of Foo6232 | Bar

[<RequireQualifiedAccess>]
module Foo6233 =
    let foo: Foo6233 = Foo6233.Foo Foo6232.foo
