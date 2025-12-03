namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4148 = Foo of Foo4147 | Bar

[<RequireQualifiedAccess>]
module Foo4148 =
    let foo: Foo4148 = Foo4148.Foo Foo4147.foo
