namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8578 = Foo of Foo8577 | Bar

[<RequireQualifiedAccess>]
module Foo8578 =
    let foo: Foo8578 = Foo8578.Foo Foo8577.foo
