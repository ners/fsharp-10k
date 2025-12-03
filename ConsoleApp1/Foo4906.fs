namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4906 = Foo of Foo4905 | Bar

[<RequireQualifiedAccess>]
module Foo4906 =
    let foo: Foo4906 = Foo4906.Foo Foo4905.foo
