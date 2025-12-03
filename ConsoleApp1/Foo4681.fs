namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4681 = Foo of Foo4680 | Bar

[<RequireQualifiedAccess>]
module Foo4681 =
    let foo: Foo4681 = Foo4681.Foo Foo4680.foo
