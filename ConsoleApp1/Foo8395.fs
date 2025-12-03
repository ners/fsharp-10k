namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8395 = Foo of Foo8394 | Bar

[<RequireQualifiedAccess>]
module Foo8395 =
    let foo: Foo8395 = Foo8395.Foo Foo8394.foo
