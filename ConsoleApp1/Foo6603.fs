namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6603 = Foo of Foo6602 | Bar

[<RequireQualifiedAccess>]
module Foo6603 =
    let foo: Foo6603 = Foo6603.Foo Foo6602.foo
