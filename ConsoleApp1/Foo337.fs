namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo337 = Foo of Foo336 | Bar

[<RequireQualifiedAccess>]
module Foo337 =
    let foo: Foo337 = Foo337.Foo Foo336.foo
