namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6753 = Foo of Foo6752 | Bar

[<RequireQualifiedAccess>]
module Foo6753 =
    let foo: Foo6753 = Foo6753.Foo Foo6752.foo
