namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5506 = Foo of Foo5505 | Bar

[<RequireQualifiedAccess>]
module Foo5506 =
    let foo: Foo5506 = Foo5506.Foo Foo5505.foo
