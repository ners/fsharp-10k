namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4733 = Foo of Foo4732 | Bar

[<RequireQualifiedAccess>]
module Foo4733 =
    let foo: Foo4733 = Foo4733.Foo Foo4732.foo
