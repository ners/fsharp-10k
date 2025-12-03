namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo942 = Foo of Foo941 | Bar

[<RequireQualifiedAccess>]
module Foo942 =
    let foo: Foo942 = Foo942.Foo Foo941.foo
