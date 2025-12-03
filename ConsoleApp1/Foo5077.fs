namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5077 = Foo of Foo5076 | Bar

[<RequireQualifiedAccess>]
module Foo5077 =
    let foo: Foo5077 = Foo5077.Foo Foo5076.foo
