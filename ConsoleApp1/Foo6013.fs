namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6013 = Foo of Foo6012 | Bar

[<RequireQualifiedAccess>]
module Foo6013 =
    let foo: Foo6013 = Foo6013.Foo Foo6012.foo
