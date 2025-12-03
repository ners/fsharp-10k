namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6238 = Foo of Foo6237 | Bar

[<RequireQualifiedAccess>]
module Foo6238 =
    let foo: Foo6238 = Foo6238.Foo Foo6237.foo
