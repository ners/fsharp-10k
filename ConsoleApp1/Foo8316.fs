namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8316 = Foo of Foo8315 | Bar

[<RequireQualifiedAccess>]
module Foo8316 =
    let foo: Foo8316 = Foo8316.Foo Foo8315.foo
