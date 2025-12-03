namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5270 = Foo of Foo5269 | Bar

[<RequireQualifiedAccess>]
module Foo5270 =
    let foo: Foo5270 = Foo5270.Foo Foo5269.foo
