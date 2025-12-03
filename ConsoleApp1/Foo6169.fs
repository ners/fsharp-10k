namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6169 = Foo of Foo6168 | Bar

[<RequireQualifiedAccess>]
module Foo6169 =
    let foo: Foo6169 = Foo6169.Foo Foo6168.foo
