namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4149 = Foo of Foo4148 | Bar

[<RequireQualifiedAccess>]
module Foo4149 =
    let foo: Foo4149 = Foo4149.Foo Foo4148.foo
