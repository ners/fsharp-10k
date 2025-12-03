namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6689 = Foo of Foo6688 | Bar

[<RequireQualifiedAccess>]
module Foo6689 =
    let foo: Foo6689 = Foo6689.Foo Foo6688.foo
