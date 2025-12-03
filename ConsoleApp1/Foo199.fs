namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo199 = Foo of Foo198 | Bar

[<RequireQualifiedAccess>]
module Foo199 =
    let foo: Foo199 = Foo199.Foo Foo198.foo
