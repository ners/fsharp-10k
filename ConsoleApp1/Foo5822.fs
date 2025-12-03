namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5822 = Foo of Foo5821 | Bar

[<RequireQualifiedAccess>]
module Foo5822 =
    let foo: Foo5822 = Foo5822.Foo Foo5821.foo
