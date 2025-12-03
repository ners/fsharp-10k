namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4337 = Foo of Foo4336 | Bar

[<RequireQualifiedAccess>]
module Foo4337 =
    let foo: Foo4337 = Foo4337.Foo Foo4336.foo
