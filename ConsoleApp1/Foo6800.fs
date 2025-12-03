namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6800 = Foo of Foo6799 | Bar

[<RequireQualifiedAccess>]
module Foo6800 =
    let foo: Foo6800 = Foo6800.Foo Foo6799.foo
