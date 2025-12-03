namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo742 = Foo of Foo741 | Bar

[<RequireQualifiedAccess>]
module Foo742 =
    let foo: Foo742 = Foo742.Foo Foo741.foo
