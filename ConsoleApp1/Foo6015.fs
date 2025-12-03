namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6015 = Foo of Foo6014 | Bar

[<RequireQualifiedAccess>]
module Foo6015 =
    let foo: Foo6015 = Foo6015.Foo Foo6014.foo
