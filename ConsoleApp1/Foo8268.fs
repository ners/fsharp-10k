namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8268 = Foo of Foo8267 | Bar

[<RequireQualifiedAccess>]
module Foo8268 =
    let foo: Foo8268 = Foo8268.Foo Foo8267.foo
