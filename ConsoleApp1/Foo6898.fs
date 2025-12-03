namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6898 = Foo of Foo6897 | Bar

[<RequireQualifiedAccess>]
module Foo6898 =
    let foo: Foo6898 = Foo6898.Foo Foo6897.foo
