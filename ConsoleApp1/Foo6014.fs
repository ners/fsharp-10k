namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6014 = Foo of Foo6013 | Bar

[<RequireQualifiedAccess>]
module Foo6014 =
    let foo: Foo6014 = Foo6014.Foo Foo6013.foo
