namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4732 = Foo of Foo4731 | Bar

[<RequireQualifiedAccess>]
module Foo4732 =
    let foo: Foo4732 = Foo4732.Foo Foo4731.foo
