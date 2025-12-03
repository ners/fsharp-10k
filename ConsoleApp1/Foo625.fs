namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo625 = Foo of Foo624 | Bar

[<RequireQualifiedAccess>]
module Foo625 =
    let foo: Foo625 = Foo625.Foo Foo624.foo
