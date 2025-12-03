namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4376 = Foo of Foo4375 | Bar

[<RequireQualifiedAccess>]
module Foo4376 =
    let foo: Foo4376 = Foo4376.Foo Foo4375.foo
