namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8307 = Foo of Foo8306 | Bar

[<RequireQualifiedAccess>]
module Foo8307 =
    let foo: Foo8307 = Foo8307.Foo Foo8306.foo
