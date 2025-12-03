namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8230 = Foo of Foo8229 | Bar

[<RequireQualifiedAccess>]
module Foo8230 =
    let foo: Foo8230 = Foo8230.Foo Foo8229.foo
