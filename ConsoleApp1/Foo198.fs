namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo198 = Foo of Foo197 | Bar

[<RequireQualifiedAccess>]
module Foo198 =
    let foo: Foo198 = Foo198.Foo Foo197.foo
