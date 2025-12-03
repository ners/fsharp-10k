namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8826 = Foo of Foo8825 | Bar

[<RequireQualifiedAccess>]
module Foo8826 =
    let foo: Foo8826 = Foo8826.Foo Foo8825.foo
