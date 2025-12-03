namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo318 = Foo of Foo317 | Bar

[<RequireQualifiedAccess>]
module Foo318 =
    let foo: Foo318 = Foo318.Foo Foo317.foo
