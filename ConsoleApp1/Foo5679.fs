namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5679 = Foo of Foo5678 | Bar

[<RequireQualifiedAccess>]
module Foo5679 =
    let foo: Foo5679 = Foo5679.Foo Foo5678.foo
