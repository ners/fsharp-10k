namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4938 = Foo of Foo4937 | Bar

[<RequireQualifiedAccess>]
module Foo4938 =
    let foo: Foo4938 = Foo4938.Foo Foo4937.foo
