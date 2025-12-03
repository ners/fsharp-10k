namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6839 = Foo of Foo6838 | Bar

[<RequireQualifiedAccess>]
module Foo6839 =
    let foo: Foo6839 = Foo6839.Foo Foo6838.foo
