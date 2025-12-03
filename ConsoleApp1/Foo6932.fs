namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6932 = Foo of Foo6931 | Bar

[<RequireQualifiedAccess>]
module Foo6932 =
    let foo: Foo6932 = Foo6932.Foo Foo6931.foo
