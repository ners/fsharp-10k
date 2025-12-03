namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6816 = Foo of Foo6815 | Bar

[<RequireQualifiedAccess>]
module Foo6816 =
    let foo: Foo6816 = Foo6816.Foo Foo6815.foo
