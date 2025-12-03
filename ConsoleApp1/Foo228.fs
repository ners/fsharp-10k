namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo228 = Foo of Foo227 | Bar

[<RequireQualifiedAccess>]
module Foo228 =
    let foo: Foo228 = Foo228.Foo Foo227.foo
