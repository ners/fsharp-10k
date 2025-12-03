namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8778 = Foo of Foo8777 | Bar

[<RequireQualifiedAccess>]
module Foo8778 =
    let foo: Foo8778 = Foo8778.Foo Foo8777.foo
