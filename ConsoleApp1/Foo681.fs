namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo681 = Foo of Foo680 | Bar

[<RequireQualifiedAccess>]
module Foo681 =
    let foo: Foo681 = Foo681.Foo Foo680.foo
