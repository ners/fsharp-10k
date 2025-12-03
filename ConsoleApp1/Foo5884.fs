namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5884 = Foo of Foo5883 | Bar

[<RequireQualifiedAccess>]
module Foo5884 =
    let foo: Foo5884 = Foo5884.Foo Foo5883.foo
