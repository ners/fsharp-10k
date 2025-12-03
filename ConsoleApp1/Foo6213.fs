namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6213 = Foo of Foo6212 | Bar

[<RequireQualifiedAccess>]
module Foo6213 =
    let foo: Foo6213 = Foo6213.Foo Foo6212.foo
