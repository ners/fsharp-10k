namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo825 = Foo of Foo824 | Bar

[<RequireQualifiedAccess>]
module Foo825 =
    let foo: Foo825 = Foo825.Foo Foo824.foo
