namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6881 = Foo of Foo6880 | Bar

[<RequireQualifiedAccess>]
module Foo6881 =
    let foo: Foo6881 = Foo6881.Foo Foo6880.foo
