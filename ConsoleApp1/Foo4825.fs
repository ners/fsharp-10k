namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4825 = Foo of Foo4824 | Bar

[<RequireQualifiedAccess>]
module Foo4825 =
    let foo: Foo4825 = Foo4825.Foo Foo4824.foo
