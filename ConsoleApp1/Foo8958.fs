namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8958 = Foo of Foo8957 | Bar

[<RequireQualifiedAccess>]
module Foo8958 =
    let foo: Foo8958 = Foo8958.Foo Foo8957.foo
