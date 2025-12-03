namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8194 = Foo of Foo8193 | Bar

[<RequireQualifiedAccess>]
module Foo8194 =
    let foo: Foo8194 = Foo8194.Foo Foo8193.foo
