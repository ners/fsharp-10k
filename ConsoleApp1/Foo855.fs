namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo855 = Foo of Foo854 | Bar

[<RequireQualifiedAccess>]
module Foo855 =
    let foo: Foo855 = Foo855.Foo Foo854.foo
