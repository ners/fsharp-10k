namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6888 = Foo of Foo6887 | Bar

[<RequireQualifiedAccess>]
module Foo6888 =
    let foo: Foo6888 = Foo6888.Foo Foo6887.foo
