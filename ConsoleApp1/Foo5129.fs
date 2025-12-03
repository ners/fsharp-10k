namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5129 = Foo of Foo5128 | Bar

[<RequireQualifiedAccess>]
module Foo5129 =
    let foo: Foo5129 = Foo5129.Foo Foo5128.foo
