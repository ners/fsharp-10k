namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5507 = Foo of Foo5506 | Bar

[<RequireQualifiedAccess>]
module Foo5507 =
    let foo: Foo5507 = Foo5507.Foo Foo5506.foo
