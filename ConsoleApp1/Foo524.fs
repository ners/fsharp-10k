namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo524 = Foo of Foo523 | Bar

[<RequireQualifiedAccess>]
module Foo524 =
    let foo: Foo524 = Foo524.Foo Foo523.foo
