namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6011 = Foo of Foo6010 | Bar

[<RequireQualifiedAccess>]
module Foo6011 =
    let foo: Foo6011 = Foo6011.Foo Foo6010.foo
