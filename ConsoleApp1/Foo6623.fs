namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6623 = Foo of Foo6622 | Bar

[<RequireQualifiedAccess>]
module Foo6623 =
    let foo: Foo6623 = Foo6623.Foo Foo6622.foo
