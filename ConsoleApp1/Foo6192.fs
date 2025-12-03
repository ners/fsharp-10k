namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6192 = Foo of Foo6191 | Bar

[<RequireQualifiedAccess>]
module Foo6192 =
    let foo: Foo6192 = Foo6192.Foo Foo6191.foo
