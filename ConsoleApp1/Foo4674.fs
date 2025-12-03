namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4674 = Foo of Foo4673 | Bar

[<RequireQualifiedAccess>]
module Foo4674 =
    let foo: Foo4674 = Foo4674.Foo Foo4673.foo
