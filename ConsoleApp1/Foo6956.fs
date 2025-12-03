namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6956 = Foo of Foo6955 | Bar

[<RequireQualifiedAccess>]
module Foo6956 =
    let foo: Foo6956 = Foo6956.Foo Foo6955.foo
