namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1809 = Foo of Foo1808 | Bar

[<RequireQualifiedAccess>]
module Foo1809 =
    let foo: Foo1809 = Foo1809.Foo Foo1808.foo
