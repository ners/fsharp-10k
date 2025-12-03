namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4162 = Foo of Foo4161 | Bar

[<RequireQualifiedAccess>]
module Foo4162 =
    let foo: Foo4162 = Foo4162.Foo Foo4161.foo
