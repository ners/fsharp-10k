namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo822 = Foo of Foo821 | Bar

[<RequireQualifiedAccess>]
module Foo822 =
    let foo: Foo822 = Foo822.Foo Foo821.foo
