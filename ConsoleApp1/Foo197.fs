namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo197 = Foo of Foo196 | Bar

[<RequireQualifiedAccess>]
module Foo197 =
    let foo: Foo197 = Foo197.Foo Foo196.foo
