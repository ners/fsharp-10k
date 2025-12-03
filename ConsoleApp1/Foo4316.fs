namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4316 = Foo of Foo4315 | Bar

[<RequireQualifiedAccess>]
module Foo4316 =
    let foo: Foo4316 = Foo4316.Foo Foo4315.foo
