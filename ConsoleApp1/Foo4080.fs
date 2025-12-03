namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4080 = Foo of Foo4079 | Bar

[<RequireQualifiedAccess>]
module Foo4080 =
    let foo: Foo4080 = Foo4080.Foo Foo4079.foo
