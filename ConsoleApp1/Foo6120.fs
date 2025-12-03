namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6120 = Foo of Foo6119 | Bar

[<RequireQualifiedAccess>]
module Foo6120 =
    let foo: Foo6120 = Foo6120.Foo Foo6119.foo
