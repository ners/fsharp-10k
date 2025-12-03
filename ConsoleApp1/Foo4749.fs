namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4749 = Foo of Foo4748 | Bar

[<RequireQualifiedAccess>]
module Foo4749 =
    let foo: Foo4749 = Foo4749.Foo Foo4748.foo
