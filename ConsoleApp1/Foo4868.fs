namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4868 = Foo of Foo4867 | Bar

[<RequireQualifiedAccess>]
module Foo4868 =
    let foo: Foo4868 = Foo4868.Foo Foo4867.foo
