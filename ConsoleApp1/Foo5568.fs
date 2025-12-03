namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5568 = Foo of Foo5567 | Bar

[<RequireQualifiedAccess>]
module Foo5568 =
    let foo: Foo5568 = Foo5568.Foo Foo5567.foo
