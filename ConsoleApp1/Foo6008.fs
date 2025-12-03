namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6008 = Foo of Foo6007 | Bar

[<RequireQualifiedAccess>]
module Foo6008 =
    let foo: Foo6008 = Foo6008.Foo Foo6007.foo
