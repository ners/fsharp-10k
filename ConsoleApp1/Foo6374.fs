namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6374 = Foo of Foo6373 | Bar

[<RequireQualifiedAccess>]
module Foo6374 =
    let foo: Foo6374 = Foo6374.Foo Foo6373.foo
