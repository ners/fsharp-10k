namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5688 = Foo of Foo5687 | Bar

[<RequireQualifiedAccess>]
module Foo5688 =
    let foo: Foo5688 = Foo5688.Foo Foo5687.foo
