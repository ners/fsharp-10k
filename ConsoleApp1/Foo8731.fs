namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8731 = Foo of Foo8730 | Bar

[<RequireQualifiedAccess>]
module Foo8731 =
    let foo: Foo8731 = Foo8731.Foo Foo8730.foo
