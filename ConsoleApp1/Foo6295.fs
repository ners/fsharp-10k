namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6295 = Foo of Foo6294 | Bar

[<RequireQualifiedAccess>]
module Foo6295 =
    let foo: Foo6295 = Foo6295.Foo Foo6294.foo
