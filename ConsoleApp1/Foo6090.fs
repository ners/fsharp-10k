namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6090 = Foo of Foo6089 | Bar

[<RequireQualifiedAccess>]
module Foo6090 =
    let foo: Foo6090 = Foo6090.Foo Foo6089.foo
