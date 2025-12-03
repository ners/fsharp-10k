namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6897 = Foo of Foo6896 | Bar

[<RequireQualifiedAccess>]
module Foo6897 =
    let foo: Foo6897 = Foo6897.Foo Foo6896.foo
