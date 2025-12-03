namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6492 = Foo of Foo6491 | Bar

[<RequireQualifiedAccess>]
module Foo6492 =
    let foo: Foo6492 = Foo6492.Foo Foo6491.foo
