namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4164 = Foo of Foo4163 | Bar

[<RequireQualifiedAccess>]
module Foo4164 =
    let foo: Foo4164 = Foo4164.Foo Foo4163.foo
