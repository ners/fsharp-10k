namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6043 = Foo of Foo6042 | Bar

[<RequireQualifiedAccess>]
module Foo6043 =
    let foo: Foo6043 = Foo6043.Foo Foo6042.foo
