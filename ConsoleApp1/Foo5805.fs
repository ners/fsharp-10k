namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5805 = Foo of Foo5804 | Bar

[<RequireQualifiedAccess>]
module Foo5805 =
    let foo: Foo5805 = Foo5805.Foo Foo5804.foo
