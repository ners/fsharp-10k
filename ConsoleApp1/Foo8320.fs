namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8320 = Foo of Foo8319 | Bar

[<RequireQualifiedAccess>]
module Foo8320 =
    let foo: Foo8320 = Foo8320.Foo Foo8319.foo
