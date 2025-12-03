namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5586 = Foo of Foo5585 | Bar

[<RequireQualifiedAccess>]
module Foo5586 =
    let foo: Foo5586 = Foo5586.Foo Foo5585.foo
