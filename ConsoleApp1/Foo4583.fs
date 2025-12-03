namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4583 = Foo of Foo4582 | Bar

[<RequireQualifiedAccess>]
module Foo4583 =
    let foo: Foo4583 = Foo4583.Foo Foo4582.foo
