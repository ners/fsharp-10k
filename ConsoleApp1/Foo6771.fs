namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6771 = Foo of Foo6770 | Bar

[<RequireQualifiedAccess>]
module Foo6771 =
    let foo: Foo6771 = Foo6771.Foo Foo6770.foo
