namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6092 = Foo of Foo6091 | Bar

[<RequireQualifiedAccess>]
module Foo6092 =
    let foo: Foo6092 = Foo6092.Foo Foo6091.foo
