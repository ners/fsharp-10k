namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8306 = Foo of Foo8305 | Bar

[<RequireQualifiedAccess>]
module Foo8306 =
    let foo: Foo8306 = Foo8306.Foo Foo8305.foo
