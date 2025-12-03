namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4228 = Foo of Foo4227 | Bar

[<RequireQualifiedAccess>]
module Foo4228 =
    let foo: Foo4228 = Foo4228.Foo Foo4227.foo
