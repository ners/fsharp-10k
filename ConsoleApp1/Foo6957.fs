namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6957 = Foo of Foo6956 | Bar

[<RequireQualifiedAccess>]
module Foo6957 =
    let foo: Foo6957 = Foo6957.Foo Foo6956.foo
