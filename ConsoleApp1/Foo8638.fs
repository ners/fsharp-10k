namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8638 = Foo of Foo8637 | Bar

[<RequireQualifiedAccess>]
module Foo8638 =
    let foo: Foo8638 = Foo8638.Foo Foo8637.foo
