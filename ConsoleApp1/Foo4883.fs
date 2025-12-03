namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4883 = Foo of Foo4882 | Bar

[<RequireQualifiedAccess>]
module Foo4883 =
    let foo: Foo4883 = Foo4883.Foo Foo4882.foo
