namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4251 = Foo of Foo4250 | Bar

[<RequireQualifiedAccess>]
module Foo4251 =
    let foo: Foo4251 = Foo4251.Foo Foo4250.foo
