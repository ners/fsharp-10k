namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6170 = Foo of Foo6169 | Bar

[<RequireQualifiedAccess>]
module Foo6170 =
    let foo: Foo6170 = Foo6170.Foo Foo6169.foo
