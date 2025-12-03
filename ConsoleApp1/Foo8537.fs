namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8537 = Foo of Foo8536 | Bar

[<RequireQualifiedAccess>]
module Foo8537 =
    let foo: Foo8537 = Foo8537.Foo Foo8536.foo
