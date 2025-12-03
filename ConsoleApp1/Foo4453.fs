namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4453 = Foo of Foo4452 | Bar

[<RequireQualifiedAccess>]
module Foo4453 =
    let foo: Foo4453 = Foo4453.Foo Foo4452.foo
