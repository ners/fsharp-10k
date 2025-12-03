namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6982 = Foo of Foo6981 | Bar

[<RequireQualifiedAccess>]
module Foo6982 =
    let foo: Foo6982 = Foo6982.Foo Foo6981.foo
