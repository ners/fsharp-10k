namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6569 = Foo of Foo6568 | Bar

[<RequireQualifiedAccess>]
module Foo6569 =
    let foo: Foo6569 = Foo6569.Foo Foo6568.foo
