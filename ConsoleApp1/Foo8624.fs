namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8624 = Foo of Foo8623 | Bar

[<RequireQualifiedAccess>]
module Foo8624 =
    let foo: Foo8624 = Foo8624.Foo Foo8623.foo
