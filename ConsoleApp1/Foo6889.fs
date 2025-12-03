namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6889 = Foo of Foo6888 | Bar

[<RequireQualifiedAccess>]
module Foo6889 =
    let foo: Foo6889 = Foo6889.Foo Foo6888.foo
