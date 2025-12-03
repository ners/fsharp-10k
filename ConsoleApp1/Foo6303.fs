namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6303 = Foo of Foo6302 | Bar

[<RequireQualifiedAccess>]
module Foo6303 =
    let foo: Foo6303 = Foo6303.Foo Foo6302.foo
