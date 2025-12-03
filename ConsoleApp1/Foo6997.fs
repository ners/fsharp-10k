namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6997 = Foo of Foo6996 | Bar

[<RequireQualifiedAccess>]
module Foo6997 =
    let foo: Foo6997 = Foo6997.Foo Foo6996.foo
