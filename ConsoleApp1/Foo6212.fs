namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6212 = Foo of Foo6211 | Bar

[<RequireQualifiedAccess>]
module Foo6212 =
    let foo: Foo6212 = Foo6212.Foo Foo6211.foo
