namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6998 = Foo of Foo6997 | Bar

[<RequireQualifiedAccess>]
module Foo6998 =
    let foo: Foo6998 = Foo6998.Foo Foo6997.foo
