namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8843 = Foo of Foo8842 | Bar

[<RequireQualifiedAccess>]
module Foo8843 =
    let foo: Foo8843 = Foo8843.Foo Foo8842.foo
