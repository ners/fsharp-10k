namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5542 = Foo of Foo5541 | Bar

[<RequireQualifiedAccess>]
module Foo5542 =
    let foo: Foo5542 = Foo5542.Foo Foo5541.foo
