namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4078 = Foo of Foo4077 | Bar

[<RequireQualifiedAccess>]
module Foo4078 =
    let foo: Foo4078 = Foo4078.Foo Foo4077.foo
