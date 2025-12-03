namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5191 = Foo of Foo5190 | Bar

[<RequireQualifiedAccess>]
module Foo5191 =
    let foo: Foo5191 = Foo5191.Foo Foo5190.foo
