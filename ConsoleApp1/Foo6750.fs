namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6750 = Foo of Foo6749 | Bar

[<RequireQualifiedAccess>]
module Foo6750 =
    let foo: Foo6750 = Foo6750.Foo Foo6749.foo
