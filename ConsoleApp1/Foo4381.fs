namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4381 = Foo of Foo4380 | Bar

[<RequireQualifiedAccess>]
module Foo4381 =
    let foo: Foo4381 = Foo4381.Foo Foo4380.foo
