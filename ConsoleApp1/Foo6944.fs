namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6944 = Foo of Foo6943 | Bar

[<RequireQualifiedAccess>]
module Foo6944 =
    let foo: Foo6944 = Foo6944.Foo Foo6943.foo
