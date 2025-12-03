namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo578 = Foo of Foo577 | Bar

[<RequireQualifiedAccess>]
module Foo578 =
    let foo: Foo578 = Foo578.Foo Foo577.foo
