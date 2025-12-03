namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6080 = Foo of Foo6079 | Bar

[<RequireQualifiedAccess>]
module Foo6080 =
    let foo: Foo6080 = Foo6080.Foo Foo6079.foo
