namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo147 = Foo of Foo146 | Bar

[<RequireQualifiedAccess>]
module Foo147 =
    let foo: Foo147 = Foo147.Foo Foo146.foo
