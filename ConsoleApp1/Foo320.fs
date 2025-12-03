namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo320 = Foo of Foo319 | Bar

[<RequireQualifiedAccess>]
module Foo320 =
    let foo: Foo320 = Foo320.Foo Foo319.foo
