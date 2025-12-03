namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4914 = Foo of Foo4913 | Bar

[<RequireQualifiedAccess>]
module Foo4914 =
    let foo: Foo4914 = Foo4914.Foo Foo4913.foo
