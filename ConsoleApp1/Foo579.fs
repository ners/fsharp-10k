namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo579 = Foo of Foo578 | Bar

[<RequireQualifiedAccess>]
module Foo579 =
    let foo: Foo579 = Foo579.Foo Foo578.foo
