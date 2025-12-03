namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6388 = Foo of Foo6387 | Bar

[<RequireQualifiedAccess>]
module Foo6388 =
    let foo: Foo6388 = Foo6388.Foo Foo6387.foo
