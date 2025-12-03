namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4370 = Foo of Foo4369 | Bar

[<RequireQualifiedAccess>]
module Foo4370 =
    let foo: Foo4370 = Foo4370.Foo Foo4369.foo
