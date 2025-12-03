namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8067 = Foo of Foo8066 | Bar

[<RequireQualifiedAccess>]
module Foo8067 =
    let foo: Foo8067 = Foo8067.Foo Foo8066.foo
