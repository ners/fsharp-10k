namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo368 = Foo of Foo367 | Bar

[<RequireQualifiedAccess>]
module Foo368 =
    let foo: Foo368 = Foo368.Foo Foo367.foo
