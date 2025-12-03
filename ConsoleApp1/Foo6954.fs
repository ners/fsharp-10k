namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6954 = Foo of Foo6953 | Bar

[<RequireQualifiedAccess>]
module Foo6954 =
    let foo: Foo6954 = Foo6954.Foo Foo6953.foo
