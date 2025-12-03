namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6906 = Foo of Foo6905 | Bar

[<RequireQualifiedAccess>]
module Foo6906 =
    let foo: Foo6906 = Foo6906.Foo Foo6905.foo
