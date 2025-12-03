namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6191 = Foo of Foo6190 | Bar

[<RequireQualifiedAccess>]
module Foo6191 =
    let foo: Foo6191 = Foo6191.Foo Foo6190.foo
