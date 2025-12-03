namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6394 = Foo of Foo6393 | Bar

[<RequireQualifiedAccess>]
module Foo6394 =
    let foo: Foo6394 = Foo6394.Foo Foo6393.foo
