namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5883 = Foo of Foo5882 | Bar

[<RequireQualifiedAccess>]
module Foo5883 =
    let foo: Foo5883 = Foo5883.Foo Foo5882.foo
