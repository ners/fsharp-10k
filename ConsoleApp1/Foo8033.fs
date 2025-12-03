namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8033 = Foo of Foo8032 | Bar

[<RequireQualifiedAccess>]
module Foo8033 =
    let foo: Foo8033 = Foo8033.Foo Foo8032.foo
