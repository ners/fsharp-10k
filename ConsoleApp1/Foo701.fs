namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo701 = Foo of Foo700 | Bar

[<RequireQualifiedAccess>]
module Foo701 =
    let foo: Foo701 = Foo701.Foo Foo700.foo
