namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6842 = Foo of Foo6841 | Bar

[<RequireQualifiedAccess>]
module Foo6842 =
    let foo: Foo6842 = Foo6842.Foo Foo6841.foo
