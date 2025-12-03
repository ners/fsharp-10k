namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4163 = Foo of Foo4162 | Bar

[<RequireQualifiedAccess>]
module Foo4163 =
    let foo: Foo4163 = Foo4163.Foo Foo4162.foo
