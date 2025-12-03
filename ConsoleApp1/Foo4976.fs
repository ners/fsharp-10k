namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4976 = Foo of Foo4975 | Bar

[<RequireQualifiedAccess>]
module Foo4976 =
    let foo: Foo4976 = Foo4976.Foo Foo4975.foo
