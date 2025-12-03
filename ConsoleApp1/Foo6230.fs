namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6230 = Foo of Foo6229 | Bar

[<RequireQualifiedAccess>]
module Foo6230 =
    let foo: Foo6230 = Foo6230.Foo Foo6229.foo
