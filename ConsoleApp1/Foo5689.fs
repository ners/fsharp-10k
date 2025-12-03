namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5689 = Foo of Foo5688 | Bar

[<RequireQualifiedAccess>]
module Foo5689 =
    let foo: Foo5689 = Foo5689.Foo Foo5688.foo
