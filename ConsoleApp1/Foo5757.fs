namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5757 = Foo of Foo5756 | Bar

[<RequireQualifiedAccess>]
module Foo5757 =
    let foo: Foo5757 = Foo5757.Foo Foo5756.foo
