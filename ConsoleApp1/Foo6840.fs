namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6840 = Foo of Foo6839 | Bar

[<RequireQualifiedAccess>]
module Foo6840 =
    let foo: Foo6840 = Foo6840.Foo Foo6839.foo
