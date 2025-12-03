namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo843 = Foo of Foo842 | Bar

[<RequireQualifiedAccess>]
module Foo843 =
    let foo: Foo843 = Foo843.Foo Foo842.foo
