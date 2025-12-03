namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6119 = Foo of Foo6118 | Bar

[<RequireQualifiedAccess>]
module Foo6119 =
    let foo: Foo6119 = Foo6119.Foo Foo6118.foo
