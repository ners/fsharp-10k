namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8753 = Foo of Foo8752 | Bar

[<RequireQualifiedAccess>]
module Foo8753 =
    let foo: Foo8753 = Foo8753.Foo Foo8752.foo
