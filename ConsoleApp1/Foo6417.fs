namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6417 = Foo of Foo6416 | Bar

[<RequireQualifiedAccess>]
module Foo6417 =
    let foo: Foo6417 = Foo6417.Foo Foo6416.foo
