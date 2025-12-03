namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4682 = Foo of Foo4681 | Bar

[<RequireQualifiedAccess>]
module Foo4682 =
    let foo: Foo4682 = Foo4682.Foo Foo4681.foo
