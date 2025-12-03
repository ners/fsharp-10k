namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4183 = Foo of Foo4182 | Bar

[<RequireQualifiedAccess>]
module Foo4183 =
    let foo: Foo4183 = Foo4183.Foo Foo4182.foo
