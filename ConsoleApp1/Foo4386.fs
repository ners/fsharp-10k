namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4386 = Foo of Foo4385 | Bar

[<RequireQualifiedAccess>]
module Foo4386 =
    let foo: Foo4386 = Foo4386.Foo Foo4385.foo
