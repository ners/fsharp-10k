namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6877 = Foo of Foo6876 | Bar

[<RequireQualifiedAccess>]
module Foo6877 =
    let foo: Foo6877 = Foo6877.Foo Foo6876.foo
