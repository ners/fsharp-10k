namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6007 = Foo of Foo6006 | Bar

[<RequireQualifiedAccess>]
module Foo6007 =
    let foo: Foo6007 = Foo6007.Foo Foo6006.foo
