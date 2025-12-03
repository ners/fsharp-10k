namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8774 = Foo of Foo8773 | Bar

[<RequireQualifiedAccess>]
module Foo8774 =
    let foo: Foo8774 = Foo8774.Foo Foo8773.foo
