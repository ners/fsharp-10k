namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo896 = Foo of Foo895 | Bar

[<RequireQualifiedAccess>]
module Foo896 =
    let foo: Foo896 = Foo896.Foo Foo895.foo
