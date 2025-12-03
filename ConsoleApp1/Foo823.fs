namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo823 = Foo of Foo822 | Bar

[<RequireQualifiedAccess>]
module Foo823 =
    let foo: Foo823 = Foo823.Foo Foo822.foo
