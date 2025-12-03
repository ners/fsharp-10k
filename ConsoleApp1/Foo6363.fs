namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6363 = Foo of Foo6362 | Bar

[<RequireQualifiedAccess>]
module Foo6363 =
    let foo: Foo6363 = Foo6363.Foo Foo6362.foo
