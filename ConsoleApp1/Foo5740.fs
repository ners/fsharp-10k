namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5740 = Foo of Foo5739 | Bar

[<RequireQualifiedAccess>]
module Foo5740 =
    let foo: Foo5740 = Foo5740.Foo Foo5739.foo
