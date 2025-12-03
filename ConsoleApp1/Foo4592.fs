namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4592 = Foo of Foo4591 | Bar

[<RequireQualifiedAccess>]
module Foo4592 =
    let foo: Foo4592 = Foo4592.Foo Foo4591.foo
