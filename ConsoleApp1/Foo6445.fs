namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6445 = Foo of Foo6444 | Bar

[<RequireQualifiedAccess>]
module Foo6445 =
    let foo: Foo6445 = Foo6445.Foo Foo6444.foo
