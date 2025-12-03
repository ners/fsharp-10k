namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2132 = Foo of Foo2131 | Bar

[<RequireQualifiedAccess>]
module Foo2132 =
    let foo: Foo2132 = Foo2132.Foo Foo2131.foo
