namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5673 = Foo of Foo5672 | Bar

[<RequireQualifiedAccess>]
module Foo5673 =
    let foo: Foo5673 = Foo5673.Foo Foo5672.foo
