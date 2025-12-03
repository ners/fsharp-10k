namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6319 = Foo of Foo6318 | Bar

[<RequireQualifiedAccess>]
module Foo6319 =
    let foo: Foo6319 = Foo6319.Foo Foo6318.foo
