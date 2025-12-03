namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6981 = Foo of Foo6980 | Bar

[<RequireQualifiedAccess>]
module Foo6981 =
    let foo: Foo6981 = Foo6981.Foo Foo6980.foo
