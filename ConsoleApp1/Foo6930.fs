namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6930 = Foo of Foo6929 | Bar

[<RequireQualifiedAccess>]
module Foo6930 =
    let foo: Foo6930 = Foo6930.Foo Foo6929.foo
