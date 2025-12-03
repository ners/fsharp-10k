namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8943 = Foo of Foo8942 | Bar

[<RequireQualifiedAccess>]
module Foo8943 =
    let foo: Foo8943 = Foo8943.Foo Foo8942.foo
