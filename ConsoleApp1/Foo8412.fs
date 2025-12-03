namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8412 = Foo of Foo8411 | Bar

[<RequireQualifiedAccess>]
module Foo8412 =
    let foo: Foo8412 = Foo8412.Foo Foo8411.foo
