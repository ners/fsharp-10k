namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6604 = Foo of Foo6603 | Bar

[<RequireQualifiedAccess>]
module Foo6604 =
    let foo: Foo6604 = Foo6604.Foo Foo6603.foo
