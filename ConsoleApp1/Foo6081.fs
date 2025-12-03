namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6081 = Foo of Foo6080 | Bar

[<RequireQualifiedAccess>]
module Foo6081 =
    let foo: Foo6081 = Foo6081.Foo Foo6080.foo
