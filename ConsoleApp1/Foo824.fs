namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo824 = Foo of Foo823 | Bar

[<RequireQualifiedAccess>]
module Foo824 =
    let foo: Foo824 = Foo824.Foo Foo823.foo
