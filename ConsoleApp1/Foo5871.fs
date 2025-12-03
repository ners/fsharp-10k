namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5871 = Foo of Foo5870 | Bar

[<RequireQualifiedAccess>]
module Foo5871 =
    let foo: Foo5871 = Foo5871.Foo Foo5870.foo
