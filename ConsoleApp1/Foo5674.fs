namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5674 = Foo of Foo5673 | Bar

[<RequireQualifiedAccess>]
module Foo5674 =
    let foo: Foo5674 = Foo5674.Foo Foo5673.foo
